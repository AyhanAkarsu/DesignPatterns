# C# Design Patterns

.NET 8 ile GoF tasarım kalıplarının 23 örneği. Mevcut örneklerin kaynak yapısı korunmuş, eksik kalıplar ayrı konsol projeleri olarak eklenmiştir.

## Kategoriler

| Kategori | Kalıplar |
|---|---|
| Creational (5) | Abstract Factory, Builder, Factory Method, Prototype, Singleton |
| Structural (7) | Adapter, Bridge, Composite, Decorator, Facade, Flyweight, Proxy |
| Behavioral (11) | Chain of Responsibility, Command, Interpreter, Iterator, Mediator, Memento, Observer, State, Strategy, Template Method, Visitor |

## Gereksinimler

- .NET SDK 8.0
- İsteğe bağlı: Visual Studio 2022

## Derleme ve çalıştırma

```sh
dotnet build DesignPatterns.sln
dotnet run --project "Behavioral Pattern/StrategyPattern/StrategyPattern.csproj"
```

23 projenin derlenip çalıştığını doğrulamak için Windows PowerShell'de:

```powershell
powershell -NoProfile -File .\Test-Examples.ps1
```

Linux/macOS:

```sh
bash test-examples.sh
```

Yeni örneklerde koşul ihlalinde uygulama sıfırdan farklı çıkış koduyla sonlanır. Mevcut örnekler için giriş noktaları, örnek çalışma çıktıları ve bazı davranış kontrolleri eklenmiştir. Composite örneği etkileşimlidir; test komutu otomatik olarak 7 (Exit) girer.

## Test durumu

Kaynak yapısı ve proje manifestleri kontrol edildi. .NET SDK bulunmayan bulut ortamında derleme ve çalışma testleri gerçekleştirilemedi; test betikleri .NET 8 SDK olan bilgisayarda çalıştırılmalıdır. Bu nedenle henüz yayınlanmış sürüm değildir.
