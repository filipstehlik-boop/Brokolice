using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace Bakalari.ViewModels;

public partial class AddGradeViewModel : ObservableObject
{
    private readonly ClassRoom _room;

    [ObservableProperty] private string _studentId = "";
    [ObservableProperty] private string _grade = "";
    [ObservableProperty] private string _errorMessage = "";
    [ObservableProperty] private string _studentName = "";

    public AddGradeViewModel(ClassRoom room) => _room = room;

    [RelayCommand]
    private void FindStudent()
    {
        if (!int.TryParse(StudentId, out int id))
        {
            ErrorMessage = "Neplatne ID.";
            StudentName = "";
            return;
        }

        Student? s = _room.FindById(id);
        if (s == null)
        {
            ErrorMessage = "Student nenalezen.";
            StudentName = "";
            return;
        }

        StudentName = $"Student: {s.FullName()}";
        ErrorMessage = "";
    }

    [RelayCommand]
    private void AddGrade()
    {
        if (!int.TryParse(StudentId, out int id))
        {
            ErrorMessage = "Neplatne ID.";
            return;
        }

        Student? s = _room.FindById(id);
        if (s == null)
        {
            ErrorMessage = "Student nenalezen.";
            return;
        }

        if (!Validation.IsValidGrade(Grade, out int grade))
        {
            ErrorMessage = "Znamka musi byt cislo 1-5.";
            return;
        }

        s.Grades.Add(grade);
        FileManager.Save(_room);
        ErrorMessage = $"Znamka {grade} pridana! Novy prumer: {s.GetAverage():F2}";
        Grade = "";
    }
}