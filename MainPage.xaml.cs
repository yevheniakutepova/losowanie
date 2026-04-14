using System.Collections.ObjectModel;
using System.Text.RegularExpressions;

namespace losowaniev5;

public class Uczen
{
    public string Nazwa { get; set; }
    public bool CzyObecny { get; set; } = true;
}

public partial class MainPage : ContentPage
{
    public ObservableCollection<Uczen> ListaUczniow { get; set; } = new ObservableCollection<Uczen>();
    string folderPath = FileSystem.AppDataDirectory;

    public MainPage()
    {
        InitializeComponent();
        ListaView.ItemsSource = ListaUczniow;
    }

    // DODAWANIE
    private async void OnDodajUczniaClicked(object sender, EventArgs e)
    {
        string imie = NowyUczenEntry.Text?.Trim();
        if (string.IsNullOrWhiteSpace(imie)) return;

        // Sprawdzanie duplikatu
        bool czyIstnieje = ListaUczniow.Any(u =>
            Regex.Replace(u.Nazwa, @"^\d+\.\s*", "").Equals(imie, StringComparison.OrdinalIgnoreCase));

        if (czyIstnieje)
        {
            bool odpowiedz = await DisplayAlert("", $"Osoba '{imie}' już tu jest. Dodać?", "Tak", "Nie");
            if (!odpowiedz) return;
        }

        int nastepnyNumer = ListaUczniow.Count + 1;
        ListaUczniow.Add(new Uczen { Nazwa = $"{nastepnyNumer}. {imie}", CzyObecny = true });
        NowyUczenEntry.Text = "";
    }

    // WCZYTYWANIE
    private async void OnWczytajClicked(object sender, EventArgs e)
    {
        string nazwa = NazwaKlasyEntry.Text?.Trim();
        if (string.IsNullOrEmpty(nazwa)) return;

        string sciezka = Path.Combine(folderPath, $"{nazwa}.txt");

        if (File.Exists(sciezka))
        {
            ListaUczniow.Clear();
            foreach (var l in File.ReadAllLines(sciezka))
                ListaUczniow.Add(new Uczen { Nazwa = l, CzyObecny = true });
        }
        else
        {
            bool stworzyc = await DisplayAlert("Brak klasy", $"Klasa '{nazwa}' nie istnieje. Stworzyć nową?", "Tak", "Nie");
            if (stworzyc)
            {
                ListaUczniow.Clear(); // TO CZYŚCI STARĄ LISTĘ Z EKRANU
            }
        }
    }

    // ZAPISYWANIE 
    private async void OnZapiszClicked(object sender, EventArgs e)
    {
        string nazwa = NazwaKlasyEntry.Text?.Trim();
        if (string.IsNullOrEmpty(nazwa) || ListaUczniow.Count == 0) return;

        string sciezka = Path.Combine(folderPath, $"{nazwa}.txt");
        File.WriteAllLines(sciezka, ListaUczniow.Select(u => u.Nazwa));

        await DisplayAlert("Sukces", "Lista zapisana!", "OK");
    }

    // LOSOWANIE
    private void OnLosujClicked(object sender, EventArgs e)
    {
        var obecni = ListaUczniow.Where(u => u.CzyObecny).ToList();
        if (obecni.Count == 0) return;

        Random rnd = new Random();
        WynikLabel.Text = " WYBRANO: " + obecni[rnd.Next(obecni.Count)].Nazwa;
    }
}