using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace ClipNest.Classes_Services
{

    public static class ClipboardMonitor
    {

        public static event Action ClipboardUpdate;

        private static NotificationForm _form;
        private static bool _isMonitoring = false;

        public static void StartMonitoring()
        {
            if (_isMonitoring) return;

            try
            {
                _form = new NotificationForm();
                _isMonitoring = true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Failed to start clipboard monitoring: {ex.Message}");
                throw;
            }
        }

        public static void StopMonitoring()
        {
            if (!_isMonitoring || _form == null || _form.IsDisposed) return;

            try
            {
                _form.Dispose();
                _isMonitoring = false;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Failed to stop clipboard monitoring: {ex.Message}");
            }
        }

        private class NotificationForm : Form
        {
            public NotificationForm()
            {
                try
                {
                    // Set up the form to receive clipboard messages
                    NativeMethods.SetParent(Handle, NativeMethods.HWND_MESSAGE);

                    // Start listening to clipboard changes
                    if (!NativeMethods.AddClipboardFormatListener(Handle))
                    {
                        int error = Marshal.GetLastWin32Error();
                        throw new System.ComponentModel.Win32Exception(error,
                            "Failed to add clipboard format listener");
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Clipboard monitor initialization failed: {ex.Message}");
                    throw;
                }
            }

            protected override void WndProc(ref Message m)
            {
                if (m.Msg == NativeMethods.WM_CLIPBOARDUPDATE)
                {
                    try
                    {
                        // Invoke the event on the UI thread if needed
                        if (ClipboardUpdate != null)
                        {
                            if (this.InvokeRequired)
                            {
                                this.BeginInvoke(new Action(() => ClipboardUpdate?.Invoke()));
                            }
                            else
                            {
                                ClipboardUpdate?.Invoke();
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"Error handling clipboard update: {ex.Message}");
                    }
                }

                base.WndProc(ref m);
            }

            protected override void Dispose(bool disposing)
            {
                try
                {
                    if (disposing && !this.IsDisposed && this.IsHandleCreated)
                    {
                        // Remove clipboard listener before disposing
                        NativeMethods.RemoveClipboardFormatListener(this.Handle);
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error disposing clipboard monitor: {ex.Message}");
                }
                finally
                {
                    base.Dispose(disposing);
                }
            }
        }

        private static class NativeMethods
        {
            public const int WM_CLIPBOARDUPDATE = 0x031D;
            public static IntPtr HWND_MESSAGE = new IntPtr(-3);

            [DllImport("user32.dll", SetLastError = true)]
            [return: MarshalAs(UnmanagedType.Bool)]
            public static extern bool AddClipboardFormatListener(IntPtr hwnd);

            [DllImport("user32.dll", SetLastError = true)]
            [return: MarshalAs(UnmanagedType.Bool)]
            public static extern bool RemoveClipboardFormatListener(IntPtr hwnd);

            [DllImport("user32.dll", SetLastError = true)]
            public static extern IntPtr SetParent(IntPtr hWndChild, IntPtr hWndNewParent);
        }
    }
}
