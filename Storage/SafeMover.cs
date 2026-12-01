using System;
using System.IO;
using System.Security.Cryptography;
using Microsoft.VisualBasic.FileIO;

namespace Putaway.Storage
{
    public static class SafeMover
    {
        public static bool MoveInto(string sourcePath, string targetDir)
        {
            if (!File.Exists(sourcePath)) return false;
            if (Directory.Exists(sourcePath)) return false;

            Directory.CreateDirectory(targetDir);
            var staging = Path.Combine(targetDir, ".putaway-incoming", Guid.NewGuid().ToString("N") + ".part");
            Directory.CreateDirectory(Path.GetDirectoryName(staging)!);

            try
            {
                File.Copy(sourcePath, staging, overwrite: false);
                if (!HashEquals(sourcePath, staging)) return false;

                var fileName = Path.GetFileName(sourcePath);
                var finalPath = Path.Combine(targetDir, fileName);
                if (File.Exists(finalPath)) finalPath = GetUniquePath(targetDir, fileName);
                File.Move(staging, finalPath);
                if (!HashEquals(sourcePath, finalPath)) { File.Delete(finalPath); return false; }

                FileSystem.DeleteFile(sourcePath, UIOption.OnlyErrorDialogs, RecycleOption.SendToRecycleBin);
                return true;
            }
            finally { if (File.Exists(staging)) File.Delete(staging); }
        }

        private static bool HashEquals(string a, string b)
        {
            using var sha = SHA256.Create();
            return ByteArraysEqual(sha.ComputeHash(File.ReadAllBytes(a)), sha.ComputeHash(File.ReadAllBytes(b)));
        }

        private static bool ByteArraysEqual(byte[] a, byte[] b)
        {
            if (a.Length != b.Length) return false;
            for (int i = 0; i < a.Length; i++) if (a[i] != b[i]) return false;
            return true;
        }

        private static string GetUniquePath(string dir, string fileName)
        {
            var name = Path.GetFileNameWithoutExtension(fileName);
            var ext = Path.GetExtension(fileName);
            var path = Path.Combine(dir, fileName);
            int n = 1;
            while (File.Exists(path)) path = Path.Combine(dir, name + " (" + n++ + ")" + ext);
            return path;
        }
    }
}