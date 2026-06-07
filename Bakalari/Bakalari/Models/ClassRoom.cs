using System.Collections.Generic;

namespace Bakalari;

public class ClassRoom
{
    
    public string Name { get; set; }
    public List<Student> Students { get; set; } = new List<Student>();
    private int _nextId = 1;

    public ClassRoom(string name)
    {
        Name = name;
    }
    
    public void RestoreNextId()
    {
        if (Students.Count == 0)
        {
            _nextId = 1;
            return;
        }

        
        int candidate = 1;
        while (Students.Exists(s => s.Id == candidate))
        {
            candidate++;
        }
        _nextId = candidate;
    }

    public Student AddStudent(string firstName, string lastName, string subject)
    {
        Student s = new Student(_nextId, firstName, lastName, subject);
        _nextId++;
        Students.Add(s);
        return s;
    }

    public bool RemoveStudent(int id)
    {
        for (int i = 0; i < Students.Count; i++)
        {
            if (Students[i].Id == id)
            {
                Students.RemoveAt(i);
                RestoreNextId();
                return true;
            }
        }
        return false;
    }

    public Student? FindById(int id) // metoda muže vratit null hodnotu
    {
        for (int i = 0; i < Students.Count; i++)
        {
            if (Students[i].Id == id)
                return Students[i];
        }
        return null;
    }

    public List<Student> Search(string query)
    {
        List<Student> result = new List<Student>();
        query = query.ToLower(); // konvertuje všechna pismena do malych

        for (int i = 0; i < Students.Count; i++)
        {
            if (Students[i].FirstName.ToLower().Contains(query) ||
                Students[i].LastName.ToLower().Contains(query)) // kontrola, zda aspon čast našeho vyhledavani odpovida seznamu
            {
                result.Add(Students[i]);
            }
        }
        return result;
    }

    public List<Student> FilterByMaxAverage(double max)
    {
        List<Student> result = new List<Student>();
        for (int i = 0; i < Students.Count; i++)
        {
            if (Students[i].GetAverage() <= max)
                result.Add(Students[i]);
        }
        return result;
    }
}