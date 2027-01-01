// Algoritmanın sırası üst sınıfta sabitlenir; alt sınıflar belirli adımları değiştirir.
Report report = new CsvReport();
if (report.Generate() != "Başlık\nAd,Değer\nSon") throw new Exception("Rapor sırası hatası");
Console.WriteLine("Template Method: OK");

abstract class Report
{
    public string Generate() => Header() + "\n" + Body() + "\n" + Footer();
    protected virtual string Header() => "Başlık";
    protected abstract string Body();
    protected virtual string Footer() => "Son";
}
sealed class CsvReport : Report { protected override string Body() => "Ad,Değer"; }
