using System.Collections.ObjectModel;

namespace MauiIssues;

public partial class MainPage : ContentPage
{
    public enum MyEnum
    {
        A,
        B,
        C,
    }
    
    public List<KeyValuePair<MyEnum, string>> Entities { get; private set; } =
    [
        new(MyEnum.A, "One"),
        new(MyEnum.B, "Two"),
        new(MyEnum.C, "Three"),
    ];

    public KeyValuePair<MyEnum, string> SelectedEntity
    {
        get => field;
        set { field = value; OnPropertyChanged(); }
    }

    public MainPage()
    {
        InitializeComponent();
        SelectedEntity = Entities[0];
        BindingContext = this;
    }
}
