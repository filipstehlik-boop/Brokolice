namespace Bakalari;

public class Validation
{
    public static bool IsValidName(string name)
    {
        if (string.IsNullOrWhiteSpace(name)) return false;
        if (name.Trim().Length < 2) return false; // funkce zabrani věcem typu " a " nebo "a" 
        return true;
    }

    public static bool IsValidGrade(string input, out int grade) // ověřeni čisla a pravdivosti zaroven
    {
        grade = 0;
        if (!int.TryParse(input, out grade)) return false;
        if (grade < 1 || grade > 5) return false;
        return true;
    }

    public static bool IsValidSubject(string subject)
    {
        if (string.IsNullOrWhiteSpace(subject)) return false;
        if (subject.Contains(';')) return false; // znak ; totiž je při zapisu do txt použit jako dělič sam o sobě
        return true;
    }
}