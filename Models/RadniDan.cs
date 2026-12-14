using SQLite;

namespace MojaZarada.Models;

public class RadniDan
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public DateTime Datum { get; set; } = DateTime.Today;
    public string Opis { get; set; } = "";
    public double Sati { get; set; }
    public decimal Zarada { get; set; }
}