using onlineF24learning;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace onlineF24learning
{
    // very small file repo, save/load plain text
    public static class courserepo
    {
        // save each line: type|id|name|students
        public static void savefile(string path, List<baseclass> list)
        {
            var sw = new StreamWriter(path);
            for (int i = 0; i < list.Count; i++)
            {
                var c = list[i];
                // write simple format for load later
                sw.WriteLine(c.GetType().Name + "|" + c.id + "|" + c.name + "|" + c.students);
            }
            sw.Close();
        }

        // load file and create simple objects
        public static List<baseclass> loadfile(string path)
        {
            var result = new List<baseclass>();
            if (!File.Exists(path)) return result;
            var lines = File.ReadAllLines(path);
            for (int i = 0; i < lines.Length; i++)
            {
                var line = lines[i];
                var parts = line.Split('|');
                if (parts.Length < 4) continue;
                int id = 0; int.TryParse(parts[1], out id);
                var name = parts[2];
                int students = 0; int.TryParse(parts[3], out students);
                // class name must match saved type
                if (parts[0] == "mathcourse") result.Add(new mathcourse(id, name, students));
                else if (parts[0] == "historycourse") result.Add(new historycourse(id, name, students));
                else if (parts[0] == "programmingcourse") result.Add(new programmingcourse(id, name, students));
            }
            return result;
        }

        // tiny validator functions, simple rules
        public static class validator
        {
            // name length min 3
            public static bool isvalidname(string name)
            {
                return !string.IsNullOrWhiteSpace(name) && name.Length >= 3;
            }

            // student count non-negative
            public static bool isvalidstudentcount(int count)
            {
                return count >= 0;
            }
        }
    }
}
