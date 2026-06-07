using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Bakalari.ViewModels;

public partial class AddStudentViewModel : ObservableObject
{
    private readonly ClassRoom _room;

    [ObservableProperty] private string _firstName = "";
    [ObservableProperty] private string _lastName = "";
    [ObservableProperty] private string _subject = "";
    [ObservableProperty] private string _errorMessage = "";

    public AddStudentViewModel(ClassRoom room) => _room = room;

    [RelayCommand]
    private void AddStudent()
    {
        if (!Validation.IsValidName(FirstName)) { ErrorMessage = "Neplatne jmeno."; return; }
        if (!Validation.IsValidName(LastName))  { ErrorMessage = "Neplatne prijmeni."; return; }
        if (!Validation.IsValidSubject(Subject)){ ErrorMessage = "Neplatny predmet."; return; }

        _room.AddStudent(FirstName, LastName, Subject);
        FileManager.Save(_room);
        ErrorMessage = "Student pridan!";
    }
}