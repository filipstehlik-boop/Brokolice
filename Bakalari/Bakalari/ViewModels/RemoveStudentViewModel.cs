using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Bakalari.ViewModels;

public partial class RemoveStudentViewModel : ObservableObject
{
    private readonly ClassRoom _room;

    [ObservableProperty] private string _studentId = "";
    [ObservableProperty] private string _studentName = "";
    [ObservableProperty] private string _errorMessage = "";

    public RemoveStudentViewModel(ClassRoom room) => _room = room;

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

        StudentName = $"Student: {s.FullName()} | {s.Subject}";
        ErrorMessage = "";
    }

    [RelayCommand]
    private void RemoveStudent()
    {
        if (!int.TryParse(StudentId, out int id))
        {
            ErrorMessage = "Neplatne ID.";
            return;
        }

        bool ok = _room.RemoveStudent(id);
        if (ok)
        {
            FileManager.Save(_room);
            ErrorMessage = "Student odstranen.";
            StudentName = "";
            StudentId = "";
        }
        else
        {
            ErrorMessage = "Student nenalezen.";
        }
    }
}