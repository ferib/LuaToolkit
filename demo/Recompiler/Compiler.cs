using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

namespace Recompiler
{
    public class Compiler
    {
        public static string LuacPath = Path.Combine(AppContext.BaseDirectory, "lua", "luac5.1.exe");     // had a problem with this??
        public static string InPath = Path.Combine(AppContext.BaseDirectory, "lua", "in");    
        public static string OutPath = Path.Combine(AppContext.BaseDirectory, "lua", "out");  

        public List<string> FullFileName;
        public List<string> FileName;
        public string Owner;
        public string Hash;

        public Compiler(string owner)
        {
            this.Owner = owner;
            this.FullFileName = new List<string>();
            this.FileName = new List<string>();
        }

        public void AddFiles(List<byte[]> Buffers, List<string> fileNames)
        {
            for (int i = 0; i < Buffers.Count; i++)
                AddFile(Buffers[i], fileNames[i]);
        }

        public void AddFile(byte[] Buffer, string fileName)
        {
            this.FileName.Add(fileName);
            fileName = this.Owner + "__" + fileName + "__" + DateTime.UtcNow.ToString("yyyy_MM_dd_HH_mm_ss");
            this.FullFileName.Add(fileName);
            Directory.CreateDirectory(InPath);
            File.WriteAllBytes(Path.Combine(InPath, fileName), Buffer);
            // TODO: hash = hash(Owner:Date:FileName)
        }

        public bool Compile()
        {
            if (!File.Exists(LuacPath))
                return false;

            Directory.CreateDirectory(OutPath);

            Process p = new Process();
            p.StartInfo.UseShellExecute = false;
            p.StartInfo.FileName = LuacPath;
            p.StartInfo.ArgumentList.Add("-o");
            p.StartInfo.ArgumentList.Add(Path.Combine(OutPath, this.Owner));
            for (int i = 0; i < this.FullFileName.Count; i++)
                p.StartInfo.ArgumentList.Add(Path.Combine(InPath, this.FullFileName[i]));
            p.Start();
            p.WaitForExit(); // timeout this?

            //if (!File.Exists(CompiledOutPath + this.FullFileName)) // fix check?
            //    return false;

            return true;
        }

        public byte[] GetCompiled()
        {
            string compiledPath = Path.Combine(OutPath, this.Owner);
            if (File.Exists(compiledPath))
                return File.ReadAllBytes(compiledPath);

            return null;
        }
    }
}
