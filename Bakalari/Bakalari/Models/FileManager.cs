using System;
using System.Collections.Generic;
using System.IO;

namespace Bakalari;

public class FileManager
{
    public static string GetPath(string className)
    {
        string appData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData); // žadost k systemu o přistup k složce na abstraktnim PC
        string folder = Path.Combine(appData, "StudentSystem"); // vytvořeni spravne cesty k složce
        Directory.CreateDirectory(folder); // vytvořeni složky
        return Path.Combine(folder, className + ".txt"); // konkretizace souboru
    }
    
    public static void Save(ClassRoom classRoom)
    {
        string path = GetPath(classRoom.Name); // zjištěni přesne adresy souboru
        List<string> lines = new List<string>();

        lines.Add("CLASS:" + classRoom.Name);

        for (int i = 0; i < classRoom.Students.Count; i++)
        {
            Student s = classRoom.Students[i];
            string grades = string.Join(",", s.Grades); // vypisovani znamek přes ,
            lines.Add(s.Id + ";" + s.FirstName + ";" + s.LastName + ";" + s.Subject + ";" + grades);
        }

        File.WriteAllLines(path, lines); // save pro počitač
    }
    
    public static ClassRoom? Load(string className) // načteni z save pro počitač (pokud existuje, jinak null)
    {
        string path = GetPath(className);
        if (!File.Exists(path)) return null;

        string[] lines = File.ReadAllLines(path);
        ClassRoom classRoom = new ClassRoom(className);

        for (int i = 0; i < lines.Length; i++)
        {
            string line = lines[i];
            if (line.StartsWith("CLASS:")) continue;
            if (string.IsNullOrWhiteSpace(line)) continue;

            string[] parts = line.Split(';'); // rozdělěni na časti podle znaku ;
            if (parts.Length < 4) continue; 

            int id = int.Parse(parts[0]);
            string firstName = parts[1];
            string lastName = parts[2];
            string subject = parts[3];

            Student s = new Student(id, firstName, lastName, subject);

            if (parts.Length >= 5 && parts[4] != "") // pokud člověk ma znamky
            {
                string[] gradeStrs = parts[4].Split(','); // rozdělěni znamek znakem ,
                for (int j = 0; j < gradeStrs.Length; j++)
                {
                    if (int.TryParse(gradeStrs[j], out int g))
                        s.Grades.Add(g);
                }
            }

            classRoom.Students.Add(s);
        }

        return classRoom;
    }
    
    public static void Export(ClassRoom classRoom, string exportPath)
    {
        List<string> lines = new List<string>();
        lines.Add("Trida: " + classRoom.Name);
        lines.Add("Datum: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm"));
        lines.Add(new string('-', 40));

        for (int i = 0; i < classRoom.Students.Count; i++)
        {
            Student s = classRoom.Students[i];
            string grades = string.Join(", ", s.Grades);
            string avg = s.GetAverage().ToString("F2");
            lines.Add($"[{s.Id}] {s.FullName()} | {s.Subject} | Znamky: {grades} | Prumer: {avg}");
        }

        File.WriteAllLines(exportPath, lines); // save pro člověka
    }
}