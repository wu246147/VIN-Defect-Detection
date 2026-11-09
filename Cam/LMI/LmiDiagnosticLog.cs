using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading;

namespace Camera
{
    // 文件按大小轮转，日志失败不能中断运动控制。所有实例共用锁，避免同时轮转同一路径。
    internal sealed class LmiDiagnosticLog
    {
        private static readonly object fileGate = new object();
        private static readonly int processId = Process.GetCurrentProcess().Id;
        private readonly long maxBytes;
        private readonly int backups;
        private readonly string session = Guid.NewGuid().ToString("N").Substring(0, 8);
        private DateTime retryAfter;
        private string lastError = string.Empty;
        internal string FilePath { get; private set; }
        internal string LastError { get { lock (fileGate) return lastError; } }
        internal LmiDiagnosticLog(string directory, long maxBytes = 5 * 1024 * 1024, int backups = 10)
        {
            if (maxBytes < 256 || backups < 1 || backups > 100) throw new ArgumentOutOfRangeException(nameof(maxBytes));
            FilePath = Path.Combine(Path.GetFullPath(directory), "LmiMotor.log"); this.maxBytes = maxBytes; this.backups = backups;
        }
        internal void Write(string message)
        {
            lock (fileGate)
            {
                if (DateTime.UtcNow < retryAfter) return;
                try
                {
                    string entry = DateTimeOffset.Now.ToString("yyyy-MM-dd HH:mm:ss.fff zzz") + " [session=" + session +
                        " pid=" + processId + " thread=" + Thread.CurrentThread.ManagedThreadId + "] " +
                        (message ?? "").Replace("\r\n", "\n").Replace("\r", "\n").Replace("\n", Environment.NewLine + "    ") + Environment.NewLine;
                    Directory.CreateDirectory(Path.GetDirectoryName(FilePath));
                    if (File.Exists(FilePath) && new FileInfo(FilePath).Length + Encoding.UTF8.GetByteCount(entry) > maxBytes)
                    {
                        string oldest = FilePath + "." + backups;
                        if (File.Exists(oldest)) File.Delete(oldest);
                        for (int i = backups - 1; i >= 1; i--)
                            if (File.Exists(FilePath + "." + i)) File.Move(FilePath + "." + i, FilePath + "." + (i + 1));
                        File.Move(FilePath, FilePath + ".1");
                    }
                    File.AppendAllText(FilePath, entry, new UTF8Encoding(false));
                    lastError = string.Empty;
                }
                catch (Exception ex)
                {
                    lastError = ex.GetType().Name + ": " + ex.Message;
                    retryAfter = DateTime.UtcNow.AddSeconds(5);
                }
            }
        }
    }
}
