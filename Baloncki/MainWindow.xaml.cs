using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace Baloncki;

public partial class MainWindow : Window
{
    // ===== TE VREDNOSTI SPREMINJAJTE =====
    int steviloBaloncev = 10;
    double hitrost = 3;                 // za koliko se balonček dvigne v enem koraku
    double velikost = 60;               // širina balončka
    Brush barva = Brushes.Crimson;      // poskusite: Gold, Green, Orange, Purple

    // ===== TEGA ZDAJ ŠE NE SPREMINJAJTE =====
    List<Ellipse> baloncki = new List<Ellipse>();
    Random nakljucje = new Random();
    DispatcherTimer ura = new DispatcherTimer();
    int poceni = 0;

    public MainWindow()
    {
        InitializeComponent();
        ura.Interval = TimeSpan.FromMilliseconds(20);
        ura.Tick += Ura_Tick;
    }

    // Izvede se ob kliku na gumb Start.
    private void btnStart_Click(object sender, RoutedEventArgs e)
    {
        nebo.Children.Clear();
        baloncki.Clear();
        poceni = 0;

        for (int i = 0; i < steviloBaloncev; i++)
        {
            DodajBaloncek();
        }
        IzpisiRezultat();
        ura.Start();
    }

    // Ustvari en balonček in ga postavi na naključno mesto.
    private void DodajBaloncek()
    {
        Ellipse baloncek = new Ellipse();
        baloncek.Width = velikost;
        baloncek.Height = velikost * 1.2;
        baloncek.Fill = barva;
        baloncek.MouseLeftButtonDown += Baloncek_Klik;

        Canvas.SetLeft(baloncek, NakljucnoLevo());
        Canvas.SetTop(baloncek, nakljucje.NextDouble() * nebo.ActualHeight);

        nebo.Children.Add(baloncek);
        baloncki.Add(baloncek);
    }

    // Izvede se vsakih 20 milisekund in premakne vse balončke.
    private void Ura_Tick(object? sender, EventArgs e)
    {
        foreach (Ellipse baloncek in baloncki)
        {
            double vrh = Canvas.GetTop(baloncek) - hitrost;

            // Balonček, ki odleti čez zgornji rob, se vrne spodaj.
            if (vrh < -baloncek.Height)
            {
                vrh = nebo.ActualHeight;
                Canvas.SetLeft(baloncek, NakljucnoLevo());
            }
            Canvas.SetTop(baloncek, vrh);
        }
    }

    // Izvede se ob kliku na balonček.
    private void Baloncek_Klik(object sender, MouseButtonEventArgs e)
    {
        Ellipse baloncek = (Ellipse)sender;
        nebo.Children.Remove(baloncek);
        baloncki.Remove(baloncek);
        poceni++;
        IzpisiRezultat();
    }

    private void IzpisiRezultat()
    {
        if (poceni == steviloBaloncev)
        {
            ura.Stop();
            txtRezultat.Text = "Bravo, vsi balončki so počeni!";
        }
        else
        {
            txtRezultat.Text = $"Počeni balončki: {poceni} od {steviloBaloncev}";
        }
    }

    private double NakljucnoLevo()
    {
        return nakljucje.NextDouble() * Math.Max(0, nebo.ActualWidth - velikost);
    }
}
