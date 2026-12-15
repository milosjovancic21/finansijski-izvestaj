using SQLite;
using MojaZarada.Models;

namespace MojaZarada.Services;

public class BazaPodataka
{
    private SQLiteAsyncConnection? _baza;

    private async Task<SQLiteAsyncConnection> InitAsync()
    {
        if (_baza is not null)
            return _baza;

        var putanja = Path.Combine(FileSystem.AppDataDirectory, "zarada.db3");
        _baza = new SQLiteAsyncConnection(putanja);
        await _baza.CreateTableAsync<RadniDan>();
        await _baza.CreateTableAsync<Trosak>();
        await _baza.CreateTableAsync<PlaniranPosao>();
        return _baza;
    }

    // ---- Radni dani ----
    public async Task<List<RadniDan>> DohvatiRadneDaneAsync()
    {
        var baza = await InitAsync();
        return await baza.Table<RadniDan>().OrderByDescending(d => d.Datum).ToListAsync();
    }

    public async Task SacuvajRadniDanAsync(RadniDan dan)
    {
        var baza = await InitAsync();
        if (dan.Id == 0)
            await baza.InsertAsync(dan);
        else
            await baza.UpdateAsync(dan);
    }

    public async Task ObrisiRadniDanAsync(RadniDan dan)
    {
        var baza = await InitAsync();
        await baza.DeleteAsync(dan);
    }

    // ---- Troškovi ----
    public async Task<List<Trosak>> DohvatiTroskoveAsync()
    {
        var baza = await InitAsync();
        return await baza.Table<Trosak>().OrderByDescending(t => t.Datum).ToListAsync();
    }

    public async Task SacuvajTrosakAsync(Trosak trosak)
    {
        var baza = await InitAsync();
        if (trosak.Id == 0)
            await baza.InsertAsync(trosak);
        else
            await baza.UpdateAsync(trosak);
    }

    public async Task ObrisiTrosakAsync(Trosak trosak)
    {
        var baza = await InitAsync();
        await baza.DeleteAsync(trosak);
    }

    // ---- Planirani poslovi ----
    public async Task<List<PlaniranPosao>> DohvatiPlaniraneAsync()
    {
        var baza = await InitAsync();
        return await baza.Table<PlaniranPosao>().OrderBy(p => p.Datum).ToListAsync();
    }

    public async Task SacuvajPlaniranPosaoAsync(PlaniranPosao posao)
    {
        var baza = await InitAsync();
        if (posao.Id == 0)
            await baza.InsertAsync(posao);
        else
            await baza.UpdateAsync(posao);
    }

    public async Task ObrisiPlaniranPosaoAsync(PlaniranPosao posao)
    {
        var baza = await InitAsync();
        await baza.DeleteAsync(posao);
    }
}
