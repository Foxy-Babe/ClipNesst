
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.IO;

namespace ClipNest.Classes_Services
{
    public class DatabaseService
    {

        private const int CommandTimeout = 30; // seconds
        private static readonly object _dbLock = new object();

        private readonly string _dbPath;
        private readonly string _connectionString;

        public DatabaseService()
        {
            _dbPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "ClipNest", "clipnest.db");
            Directory.CreateDirectory(Path.GetDirectoryName(_dbPath));
            _connectionString = $"Data Source={_dbPath};Version=3;";
            InitializeDatabase();
        }

        private void InitializeDatabase()
        {
            try
            {
                using (var conn = new SQLiteConnection(_connectionString))
                {
                    conn.Open();

                    var createClipboardItems = new SQLiteCommand(
                        @"CREATE TABLE IF NOT EXISTS clipboard_items (
                            id INTEGER PRIMARY KEY AUTOINCREMENT,
                            content LONGTEXT NOT NULL,
                            is_image INTEGER NOT NULL,
                            is_pinned INTEGER NOT NULL,
                            created_at TEXT NOT NULL,
                            original_width INTEGER,
                            original_height INTEGER
                        );", conn);
                    createClipboardItems.ExecuteNonQuery();

                    var createTags = new SQLiteCommand(
                        @"CREATE TABLE IF NOT EXISTS tags (
                            id INTEGER PRIMARY KEY AUTOINCREMENT,
                            item_id INTEGER NOT NULL,
                            tag_name TEXT NOT NULL,
                            FOREIGN KEY(item_id) REFERENCES clipboard_items(id) ON DELETE CASCADE
                        );", conn);
                    createTags.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                File.WriteAllText(GetLogPath("database_error.log"), $"{DateTime.Now}: SQLite init error - {ex.Message}\n");
                throw;
            }
        }

        public int AddClipboardItem(string content, bool isImage, bool isPinned = false)
        {
            try
            {
                lock (_dbLock)
                {
                    using (var conn = new SQLiteConnection(_connectionString))
                    {
                        conn.Open();
                        var cmd = new SQLiteCommand(
                            "INSERT INTO clipboard_items (content, is_image, is_pinned, created_at) " +
                            "VALUES (@content, @isImage, @isPinned, @createdAt); SELECT last_insert_rowid();", conn);

                        cmd.Parameters.AddWithValue("@content", content);
                        cmd.Parameters.AddWithValue("@isImage", isImage ? 1 : 0);
                        cmd.Parameters.AddWithValue("@isPinned", isPinned ? 1 : 0);
                        cmd.Parameters.AddWithValue("@createdAt", DateTime.Now.ToString("o"));

                        return Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }
            }
            catch (Exception ex)
            {
                File.WriteAllText(GetLogPath("database_error.log"), $"{DateTime.Now}: Add item failed - {ex.Message}\n");
                throw;
            }
        }

        public void BulkInsertItems(List<ClipboardItem> items)
        {
            if (items == null || items.Count == 0) return;

            try
            {
                lock (_dbLock)
                {
                    using (var conn = new SQLiteConnection(_connectionString))
                    {
                        conn.Open();
                        using (var transaction = conn.BeginTransaction())
                        {
                            var cmd = new SQLiteCommand(
                                "INSERT INTO clipboard_items (content, is_image, is_pinned, created_at) VALUES (@content, @isImage, @isPinned, @createdAt)", conn, transaction);

                            cmd.Parameters.Add("@content", DbType.String);
                            cmd.Parameters.Add("@isImage", DbType.Int32);
                            cmd.Parameters.Add("@isPinned", DbType.Int32);
                            cmd.Parameters.Add("@createdAt", DbType.String);

                            foreach (var item in items)
                            {
                                cmd.Parameters["@content"].Value = item.Content;
                                cmd.Parameters["@isImage"].Value = item.IsImage ? 1 : 0;
                                cmd.Parameters["@isPinned"].Value = item.IsPinned ? 1 : 0;
                                cmd.Parameters["@createdAt"].Value = item.CreatedAt.ToString("o");
                                cmd.ExecuteNonQuery();
                            }

                            transaction.Commit();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                File.WriteAllText(GetLogPath("database_error.log"), $"{DateTime.Now}: Bulk insert failed - {ex.Message}\n");
                throw;
            }
        }

        public List<ClipboardItem> GetAllItems()
        {
            var items = new List<ClipboardItem>();
            try
            {
                lock (_dbLock)
                {
                    using (var conn = new SQLiteConnection(_connectionString))
                    {
                        conn.Open();
                        var cmd = new SQLiteCommand("SELECT * FROM clipboard_items ORDER BY created_at DESC", conn);

                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                items.Add(new ClipboardItem
                                {
                                    Id = reader.GetInt32(reader.GetOrdinal("id")),
                                    Content = reader.GetString(reader.GetOrdinal("content")),
                                    IsImage = reader.GetInt32(reader.GetOrdinal("is_image")) == 1,
                                    IsPinned = reader.GetInt32(reader.GetOrdinal("is_pinned")) == 1,
                                    CreatedAt = DateTime.Parse(reader.GetString(reader.GetOrdinal("created_at"))),
                                    OriginalWidth = reader.IsDBNull(reader.GetOrdinal("original_width")) ? 0 : reader.GetInt32(reader.GetOrdinal("original_width")),
                                    OriginalHeight = reader.IsDBNull(reader.GetOrdinal("original_height")) ? 0 : reader.GetInt32(reader.GetOrdinal("original_height"))
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                File.WriteAllText(GetLogPath("database_error.log"), $"{DateTime.Now}: Load items failed - {ex.Message}\n");
                throw;
            }

            return items;
        }

        public void DeleteItem(int itemId)
        {
            try
            {
                using (var conn = new SQLiteConnection(_connectionString))
                {
                    conn.Open();
                    var cmd = new SQLiteCommand("DELETE FROM clipboard_items WHERE id = @id", conn);
                    cmd.Parameters.AddWithValue("@id", itemId);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                File.WriteAllText(GetLogPath("database_error.log"), $"{DateTime.Now}: Delete item failed - {ex.Message}\n");
                throw;
            }
        }

        public void DeleteItemsWithContentStartingWith(string contentStart)
        {
            try
            {
                using (var conn = new SQLiteConnection(_connectionString))
                {
                    conn.Open();
                    var cmd = new SQLiteCommand("DELETE FROM clipboard_items WHERE content LIKE @contentStart", conn);
                    cmd.Parameters.AddWithValue("@contentStart", contentStart + "%");
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                File.WriteAllText(GetLogPath("database_error.log"), $"{DateTime.Now}: Delete by content failed - {ex.Message}\n");
                throw;
            }
        }

        public void UpdatePinnedStatus(int itemId, bool isPinned)
        {
            try
            {
                using (var conn = new SQLiteConnection(_connectionString))
                {
                    conn.Open();
                    var cmd = new SQLiteCommand(
                        "UPDATE clipboard_items SET is_pinned = @isPinned, created_at = @createdAt WHERE id = @id", conn);

                    cmd.Parameters.AddWithValue("@isPinned", isPinned ? 1 : 0);
                    cmd.Parameters.AddWithValue("@createdAt", DateTime.Now.ToString("o"));
                    cmd.Parameters.AddWithValue("@id", itemId);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                File.WriteAllText(GetLogPath("database_error.log"), $"{DateTime.Now}: Update pin failed - {ex.Message}\n");
                throw;
            }
        }

        public void AddTag(int itemId, string tagName)
        {
            try
            {
                using (var conn = new SQLiteConnection(_connectionString))
                {
                    conn.Open();
                    var cmd = new SQLiteCommand("INSERT INTO tags (item_id, tag_name) VALUES (@itemId, @tagName)", conn);
                    cmd.Parameters.AddWithValue("@itemId", itemId);
                    cmd.Parameters.AddWithValue("@tagName", tagName);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                File.WriteAllText(GetLogPath("database_error.log"), $"{DateTime.Now}: Add tag failed - {ex.Message}\n");
                throw;
            }
        }

        public List<string> GetTagsForItem(int itemId)
        {
            var tags = new List<string>();
            try
            {
                using (var conn = new SQLiteConnection(_connectionString))
                {
                    conn.Open();
                    var cmd = new SQLiteCommand("SELECT tag_name FROM tags WHERE item_id = @itemId", conn);
                    cmd.Parameters.AddWithValue("@itemId", itemId);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            tags.Add(reader.GetString(0));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                File.WriteAllText(GetLogPath("database_error.log"), $"{DateTime.Now}: Get tags failed - {ex.Message}\n");
                throw;
            }

            return tags;
        }

        private string GetLogPath(string fileName)
        {
            string folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "ClipNest", "Logs");
            Directory.CreateDirectory(folder);
            return Path.Combine(folder, fileName);
        }
    }

    public class ClipboardItem
    {
        public int Id { get; set; }
        public string Content { get; set; }
        public bool IsImage { get; set; }
        public bool IsPinned { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<string> Tags { get; set; } = new List<string>();
        public int OriginalWidth { get; set; }
        public int OriginalHeight { get; set; }
    }

}



