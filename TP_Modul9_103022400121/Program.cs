using System;
using System.IO;
using System.Text.Json;

public class CovidConvig
{
    public string satuan_suhu { get; set; }
    public string batas_hari_demam { get; set; }
    public string pesan_ditolak { get; set; }
    public string pesan_diterima { get; set; }

    public CovidConvig()
    {
        try
        {
            string fileJson = File.ReadAllText("Covid_convig.json");
            CovidConvig configData = JsonSerializer.Deserialize<CovidConvig>(fileJson);

            this.satuan_suhu = configData.satuan_suhu == "CONFIG1" ? "celcius" : configData.satuan_suhu;
            this.batas_hari_demam = configData.batas_hari_demam == "CONFIG2" ? "14" : configData.batas_hari_demam;
            this.pesan_ditolak = configData.pesan_ditolak == "CONFIG3" ? "Anda tidak diperbolehkan masuk ke dalam gedung ini" : configData.pesan_ditolak;
            this.pesan_diterima = configData.pesan_diterima == "CONFIG4" ? "Anda dipersilahkan untuk masuk ke dalam gedung ini" : configData.pesan_diterima;
        }
        catch
        {
            this.satuan_suhu = "celcius";
            this.batas_hari_demam = "14";
            this.pesan_ditolak = "Anda tidak diperbolehkan masuk ke dalam gedung ini";
            this.pesan_diterima = "Anda dipersilahkan untuk masuk ke dalam gedung ini";
        }
    }

    public void UbahSatuan()
    {
        if (this.satuan_suhu == "celcius")
        {
            this.satuan_suhu = "fahrenheit";
        }
        else
        {
            this.satuan_suhu = "celcius";
        }
    }

    public static void Main(string[] args)
    {
        CovidConvig config = new CovidConvig();

        Console.Write($"Berapa suhu badan anda saat ini? Dalam nilai {config.satuan_suhu}: ");
        double inputSuhu = double.Parse(Console.ReadLine());

        Console.Write("Berapa hari yang lalu terakhir memiliki gejala demam? ");
        int inputHari = int.Parse(Console.ReadLine());

        bool suhuAman = false;
        if (config.satuan_suhu == "celcius")
        {
            suhuAman = (inputSuhu >= 36.5 && inputSuhu <= 37.5);
        }
        else
        {
            suhuAman = (inputSuhu >= 97.7 && inputSuhu <= 99.5);
        }

        bool hariAman = (inputHari < int.Parse(config.batas_hari_demam));

        if (suhuAman && hariAman)
        {
            Console.WriteLine(config.pesan_diterima);
        }
        else
        {
            Console.WriteLine(config.pesan_ditolak);
        }
        config.UbahSatuan();
    }
}