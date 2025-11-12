Pos Cheat Sheet UI

//Bindings Im UI

Um etwas im UI anzeigen zu können mit Binding
muss man es in der Mainwindow.cs mit einem {get} versehen.

//Dispatcher
//Wird benötigt um dem UI Thread eine Änderung zukommen zu lässen
// benötigt wenn mehrer Threads auf UI Thread zugreifen wollen
// wenn man UI Änderung von einer anderen Klasse als Mainwindow machen möchte
//	da andere Klassen nicht am Main UI thread arbeiten

Application.Current.Dispatcher.Invoke(() => Namen.Clear()); 
// führt sofort was (blockiert Thread bis ausgeführt

Application.Current.Dispatcher.BeginInvoke(() => Namen.Clear());
// führt irgendwann aus, macht gleich weiter

//mit INotifyPropertyChanged:
public partial class MainWindow : Window, INotifyPropertyChanged

public Mainwindow() {
	DataContext = this; //man sagt dem Mainwindow wo es etwas ändern soll (in der XAML)
	//-> connection zu XAML
}

public event PropertyChangedEventHandler? PropertyChanged;
protected void OnPropertyChanged([CallerMemberName] string name = null)
{
    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}

public string textInTextBox
{
    get { return _textInTextBox; }
    set { _textInTextBox = value;
        OnPropertyChanged(); // ändert automatisch
    }
}

// GANZ WICHTIG!!!!!
// Bindings im UI gehen nur auf Getter / Setter nicht auf die Variable!!!!!!!

//Listen im UI ausgeben

ObservableCollection<T> // = Liste mit automatischen UI-Updates.

public ObservableCollection<string> Namen { get; set; }
    = new ObservableCollection<string>();

<ListBox ItemsSource="{Binding Namen}" /> //XAML

//außerhalb von Mainwindow hinzufügen
Application.Current.Dispatcher.Invoke(() => Namen.Clear()); //Liste clearen
Application.Current.Dispatcher.Invoke(() => Namen.Add()); //hinzufügen


//Komplexe elemente anzeigen: z.B.: Klassen

public class Person
{
    public string Name { get; set; }
    public int Alter { get; set; }
}

public ObservableCollection<Person> Personen { get; set; } = new();

<ListBox ItemsSource="{Binding Personen}">
    <ListBox.ItemTemplate>
        <DataTemplate>
            <StackPanel Orientation="Horizontal">
                <TextBlock Text="{Binding Name}" Width="100"/>
                <TextBlock Text="{Binding Alter}" />
            </StackPanel>
        </DataTemplate>
    </ListBox.ItemTemplate>
</ListBox>


//Slider mit ganzen Zahlen + Binding

<StackPanel Orientation="Horizontal" Margin="0,8">
    <Slider Minimum="1" Maximum="20"
            TickFrequency="1" IsSnapToTickEnabled="True"
            Value="{Binding ThreadCount, Mode=TwoWay}" Width="200"/>
    <TextBlock Text="{Binding ThreadCount}"/>
</StackPanel>


//Queue im UI anzeigen

public ConcurrentQueue<string> Q { get; } = new();
public ObservableCollection<string> QView { get; } = new();

public void EnqueueItem(string item)
{
    Q.Enqueue(item);
    Application.Current.Dispatcher.BeginInvoke(() => QView.Add(item));
}


public bool TryDequeueItem()
{
    if (Q.TryDequeue(out var item))
    {
        Application.Current.Dispatcher.BeginInvoke(() => {
            if (QView.Count > 0) QView.RemoveAt(0);
        });
        return true;
    }
    return false;
}

<GroupBox Header="Queue" Margin="0,8,0,0">
    <ListBox ItemsSource="{Binding QView}">
        <ListBox.ItemTemplate>
            <DataTemplate>
                <TextBlock Text="{Binding}" />
            </DataTemplate>
        </ListBox.ItemTemplate>
    </ListBox>
</GroupBox>

