// Tiện ích chung cho test EditMode: tìm gốc repo (thư mục có Assets), đọc tệp mẫu.
using System;
using System.IO;

namespace LacKiem.Tests
{
    public static class TestUtil
    {
        /// <summary>Gốc repo: đi lên từ thư mục làm việc (Unity) hoặc thư mục chứa dll test (dotnet test) tới khi thấy thư mục Assets</summary>
        public static string RepoRoot()
        {
            foreach (var start in new[] { Directory.GetCurrentDirectory(), AppDomain.CurrentDomain.BaseDirectory })
            {
                var d = new DirectoryInfo(start);
                while (d != null)
                {
                    if (Directory.Exists(Path.Combine(d.FullName, "Assets"))) return d.FullName;
                    d = d.Parent;
                }
            }
            throw new DirectoryNotFoundException("Không tìm thấy gốc repo (thư mục có Assets)");
        }

        /// <summary>Tệp mẫu trong Assets/Game/Tests/Fixtures</summary>
        public static string Fixture(string name) => File.ReadAllText(Path.Combine(RepoRoot(), "Assets", "Game", "Tests", "Fixtures", name));
    }
}
