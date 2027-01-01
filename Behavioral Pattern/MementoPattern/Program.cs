// Nesne, iç durumunu bir anlık görüntü ile kaydeder ve geri yükler.
var editor = new Editor();
editor.Text = "İlk sürüm";
var snapshot = editor.Save();
editor.Text = "İkinci sürüm";
editor.Restore(snapshot);
if (editor.Text != "İlk sürüm") throw new Exception("Geri yükleme hatası");
Console.WriteLine("Memento: OK");

sealed record Snapshot(string Text);
sealed class Editor
{
    public string Text { get; set; } = "";
    public Snapshot Save() => new(Text);
    public void Restore(Snapshot snapshot) => Text = snapshot.Text;
}
