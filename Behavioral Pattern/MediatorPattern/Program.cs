// Nesneler birbirleriyle doğrudan değil, merkezi bir arabulucu üzerinden konuşur.
var room = new ChatRoom();
var alice = new Member("Ayşe", room);
var bob = new Member("Ali", room);
room.Register(alice); room.Register(bob);
alice.Send("Merhaba");
if (alice.Messages.Count != 0 || bob.Messages.Single() != "Ayşe: Merhaba")
    throw new Exception("Mesaj yönlendirme hatası");
Console.WriteLine("Mediator: OK");

sealed class ChatRoom
{
    private readonly List<Member> _members = new();
    public void Register(Member member) { if (!_members.Contains(member)) _members.Add(member); }
    public void Send(Member sender, string message)
    {
        foreach (var member in _members.Where(m => m != sender))
            member.Receive(sender.Name + ": " + message);
    }
}
sealed class Member(string name, ChatRoom room)
{
    public string Name { get; } = name;
    public List<string> Messages { get; } = new();
    public void Send(string message) => room.Send(this, message);
    public void Receive(string message) => Messages.Add(message);
}
