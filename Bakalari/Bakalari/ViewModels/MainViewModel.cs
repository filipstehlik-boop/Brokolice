using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Bakalari.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private ClassRoom _room;

    [ObservableProperty]
    private object _currentView;

    public MainViewModel()
    {
        _room = FileManager.Load("IT2C") ?? new ClassRoom("IT2C");
        _room.RestoreNextId();
        CurrentView = new StudentListViewModel(_room);
    }

    [RelayCommand]
    private void ShowStudents() => CurrentView = new StudentListViewModel(_room);

    [RelayCommand]
    private void ShowAddStudent() => CurrentView = new AddStudentViewModel(_room);
    
    [RelayCommand]
    private void ShowAddGrade() => CurrentView = new AddGradeViewModel(_room);
    
    [RelayCommand]
    private void ShowRemoveStudent() => CurrentView = new RemoveStudentViewModel(_room);
}