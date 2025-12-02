using StudentJsonTxt.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentJsonTxt.Repositories
{
    internal class StudentRepositoryTxt
    {
        private readonly string _filePath;

        public StudentRepositoryTxt(string filePath = "students.txt")
        {
            _filePath = filePath;
        }

        public void Save(List<Student> students)
        {
            var lines = new List<string>();

            foreach (var s in students)
            {
                lines.Add($"{s.Name};{s.Grade}");
            }

            File.AppendAllLines(_filePath, lines);
        }

        public List<Student> Load()
        {
            var list = new List<Student>();

            if (!File.Exists(_filePath))
                return list;

            var lines = File.ReadAllLines(_filePath);

            foreach (var line in lines)
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                var parts = line.Split(';');
                if (parts.Length != 2)
                    continue;

                var name = parts[0];
                if (!int.TryParse(parts[1], out int grade))
                    continue;

                list.Add(new Student(name, grade));

            }

            return list;
        }

    }
}
