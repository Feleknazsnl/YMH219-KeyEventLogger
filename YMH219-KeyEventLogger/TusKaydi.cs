using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace YMH219_KeyEventLogger
{
    public class TusKaydi
    {
        public DateTime Zaman { get; set; }
        public string OlayTuru { get; set; } = string.Empty;
        public string TusAdi { get; set; } = string.Empty;
        public int TusKodu { get; set; }
        public string Karakter { get; set; } = "-";
        public string YardimciTuslar { get; set; } = "Yok";

        public string ZamanMetni => Zaman.ToString("HH:mm:ss.fff");
    }

    public class LogYoneticisi
    {
        private readonly List<TusKaydi> _kayitlar = new List<TusKaydi>();

        public IReadOnlyList<TusKaydi> Kayitlar => _kayitlar.AsReadOnly();
        public int ToplamKayitSayisi => _kayitlar.Count;

        public void KayitEkle(TusKaydi kayit)
        {
            _kayitlar.Add(kayit);
        }

        public void Temizle()
        {
            _kayitlar.Clear();
        }

        public string EnSikBasilanTusuBul()
        {
            var enSik = _kayitlar
                .Where(k => k.OlayTuru == "KeyDown")
                .GroupBy(k => k.TusAdi)
                .OrderByDescending(g => g.Count())
                .FirstOrDefault();

            return enSik == null ? "-" : $"{enSik.Key} ({enSik.Count()}x)";
        }

        public void DosyayaAktar(string dosyaYolu)
        {
            bool csvMi = dosyaYolu.EndsWith(".csv", StringComparison.OrdinalIgnoreCase);
            StringBuilder sb = new StringBuilder();

            if (csvMi)
            {
                sb.AppendLine("Zaman;OlayTuru;TusAdi;TusKodu;Karakter;YardimciTuslar");
                foreach (var k in _kayitlar)
                {
                    sb.AppendLine($"{k.ZamanMetni};{k.OlayTuru};{k.TusAdi};{k.TusKodu};{k.Karakter};{k.YardimciTuslar}");
                }
            }
            else
            {
                sb.AppendLine("=== YMH219 KLAVYE OLAY KAYIT RAPORU ===");
                sb.AppendLine($"Oluşturulma Tarihi: {DateTime.Now:dd.MM.yyyy HH:mm:ss}");
                sb.AppendLine($"Toplam Olay Sayısı: {ToplamKayitSayisi}");
                sb.AppendLine(new string('-', 65));

                foreach (var k in _kayitlar)
                {
                    sb.AppendLine($"[{k.ZamanMetni}] {k.OlayTuru,-9} | Tuş: {k.TusAdi,-14} | Kod: {k.TusKodu,-4} | Karakter: {k.Karakter,-4} | Modifiers: {k.YardimciTuslar}");
                }
            }

            File.WriteAllText(dosyaYolu, sb.ToString(), Encoding.UTF8);
        }
    }
}
