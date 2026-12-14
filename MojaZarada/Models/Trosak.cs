using SQLite;

namespace MojaZarada.Models;

public class Trosak
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public DateTime Datum { get; set; } = DateTime.Today;
    public string Opis { get; set; } = "";
    public string Kategorija { get; set; } = "";
    public decimal Iznos { get; set; }
}