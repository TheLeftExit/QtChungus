using System.Drawing;
using System.IO.Pipelines;
using QtChungus;
using QtChungus.Internal;

using var qApp = new QApplication();

qApp.Run(async () =>
{
    var mainWindow = new QMainWindow() with
    {
        Size = new(500, 300),
#if DEBUG
        WindowTitle = "QtChungus.Demo (DEBUG)",
#else
        WindowTitle = "QtChungus.Demo (RELEASE)",
#endif
    };
    var rootLayout = mainWindow.UseVBoxLayout();
    var row1Layout = rootLayout.AddLayout<QHBoxLayout>();
    var button = row1Layout.AddWidget<QPushButton>() with
    {
        Text = "Click me!"
    };
    var textEdit = row1Layout.AddWidget<QLineEdit>();
    textEdit.PlaceholderText = "Type something!";

    var treeView = rootLayout.AddWidget<QTreeView>();
    var row3Layout = rootLayout.AddLayout<QHBoxLayout>();
    var addButton = row3Layout.AddWidget<QPushButton>() with
    {
        Text = "Add after last"
    };
    var removeButton = row3Layout.AddWidget<QPushButton>() with
    {
        Text = "Remove first"
    };

    var view = new AdHocView<MyViewModel>(mainWindow);
    view.SetBinding(button, x => x.Text, x => x.ButtonText);
    view.SetBinding(textEdit, x => x.Text, x => x.ButtonText);
    view.SetCommand(button, x => x.OnClicked, x => x.Fire);
    view.SetModel(treeView, x => x.List, x =>
    {
        x.AddColumn(row => row.Value);
        x.AddColumn(row => row.ValueDouble);
        x.AddColumn(row => row.Checked);
        x.BindSelectedRow(x => x.Current);
    });
    view.SetCommand(addButton, x => x.OnClicked, x => x.Add);
    view.SetCommand(removeButton, x => x.OnClicked, x => x.Remove);

    await view.ShowAsync(new MyViewModel());
    return 0;
});

public class MyClass : BindableBase
{
    public string? Value { get; set => SetValue(ref field, value); }
    public double ValueDouble { get; set => SetValue(ref field, value); }
    public bool Checked { get; set => SetValue(ref field, value); }
}

public class MyViewModel : BindableBase
{
    private int counter = 0;
    public string? ButtonText
    {
        get => field;
        set => SetValue(ref field, value);
    }

    public void Fire()
    {
        ButtonText = $"Clicked {++counter} times";
    }

    public QcList<MyClass> List { get; } = [.. Enumerable.Range(0, 5).Select(x => new MyClass { Value = x.ToString() })];

    public void Add() => List.Add(new(){ Value = "99"});
    public void Remove() => List.Remove(Current!);
    public MyClass? Current
    {
        get;
        set
        {
            SetValue(ref field, value);
            ButtonText = value?.Value;
        }
    }
}