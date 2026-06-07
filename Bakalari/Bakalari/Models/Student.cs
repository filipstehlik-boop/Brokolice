using System.Collections.Generic;

namespace Bakalari;

public class Student
{
    public int Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public List<int> Grades { get; set; } = new List<int>();
    public string Subject { get; set; }
    public string GradesDisplay => string.Join(", ", Grades);
    public double Average => GetAverage();

    public Student(int id, string firstName, string lastName, string subject)
    {
        Id = id;
        FirstName = firstName;
        LastName = lastName;
        Subject = subject;
    }

    public string FullName()
    {
        return FirstName + " " + LastName;
    }

    public double GetAverage()
    {
        if (Grades.Count == 0) return 0;

        int sum = 0;
        for (int i = 0; i < Grades.Count; i++)
        {
            sum += Grades[i];
        }
        return (double)sum / Grades.Count;
    }
}