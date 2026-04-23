using Avalonia.Controls;
using Avalonia.Interactivity;
using System;
using System.Collections.Generic;
using System.Linq;

namespace lab7;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    public void ButtonClicked(object? sender, RoutedEventArgs e)
    {
        string dna = InputDna.Text ?? "";
        dna = dna.Trim().ToUpper();

        if (string.IsNullOrWhiteSpace(dna))
        {
            OutputBox.Text = "Wpisz sekwencjê DNA.";
            return;
        }

        if (dna.Length < 4)
        {
            OutputBox.Text = "Sekwencja musi mieæ co najmniej 4 znaki.";
            return;
        }

        if (!dna.All(c => c == 'A' || c == 'C' || c == 'G' || c == 'T'))
        {
            OutputBox.Text = "Sekwencja mo¿e zawieraæ tylko litery: A, C, G, T.";
            return;
        }

        Dictionary<string, int> counts = new();

        for (int i = 0; i <= dna.Length - 4; i++)
        {
            string fragment = dna.Substring(i, 4);

            if (counts.ContainsKey(fragment))
                counts[fragment]++;
            else
                counts[fragment] = 1;
        }

        var resultLines = counts
            .OrderBy(x => x.Key)
            .Select(x => $"{x.Key}: {x.Value}");

        OutputBox.Text = string.Join(Environment.NewLine, resultLines);
    }

    public void ClearClicked(object? sender, RoutedEventArgs e)
    {
        InputDna.Text = "";
        OutputBox.Text = "";
    }
}