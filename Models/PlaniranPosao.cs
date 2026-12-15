using SQLite;

namespace MojaZarada.Models;

public class PlaniranPosao
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public DateTime Datum { get; set; }      // datum i vreme početka
    public string Opis { get; set; } = "";
    public bool Podsetnik { get; set; } = true;
}