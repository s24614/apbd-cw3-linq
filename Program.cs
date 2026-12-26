using System.Text;
using LinqConsoleLab.PL.Data;

Console.OutputEncoding = Encoding.UTF8;
DaneUczelni.Inicjalizuj();

foreach (var wiersz in DaneUczelni.PobierzPodsumowanie())
{
    Console.WriteLine(wiersz);
}
