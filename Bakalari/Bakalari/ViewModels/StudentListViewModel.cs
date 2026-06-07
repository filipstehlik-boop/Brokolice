using System;
using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Bakalari.ViewModels;

public partial class StudentListViewModel : ObservableObject
{
    private readonly ClassRoom _room;
    private readonly ObservableCollection<Student> _allStudents;

    [ObservableProperty]
    private ObservableCollection<Student> _students;

    [ObservableProperty]
    private string _filterText = "";

    [ObservableProperty]
    private string _maxAverageText = "";
    
    [ObservableProperty]
    private string _subjectFilter = "";

    public StudentListViewModel(ClassRoom room)
    {
        _room = room;
        _allStudents = new ObservableCollection<Student>(room.Students);
        _students = new ObservableCollection<Student>(_allStudents);
    }

    [RelayCommand]
    private void ApplyFilter()
    {
        var filtered = _allStudents.AsEnumerable();
        
        if (!string.IsNullOrWhiteSpace(FilterText))
        {
            filtered = filtered.Where(s =>
                s.FirstName.Contains(FilterText, StringComparison.OrdinalIgnoreCase) ||
                s.LastName.Contains(FilterText, StringComparison.OrdinalIgnoreCase));
        }
        
        if (!string.IsNullOrWhiteSpace(SubjectFilter))
        {
            filtered = filtered.Where(s =>
                s.Subject.Contains(SubjectFilter, StringComparison.OrdinalIgnoreCase));
        }
        
        if (double.TryParse(MaxAverageText, out double max))
        {
            filtered = filtered.Where(s => s.GetAverage() <= max);
        }

        Students = new ObservableCollection<Student>(filtered);
    }

    [RelayCommand]
    private void ClearFilter()
    {
        FilterText = "";
        MaxAverageText = "";
        SubjectFilter = "";
        Students = new ObservableCollection<Student>(_allStudents);
    }
}