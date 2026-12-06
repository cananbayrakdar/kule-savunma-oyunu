# 🏰 Kule Savunma Oyunu (C# / WinForms)

Nesneye Dayalı Programlama dersi için C# ve Windows Forms ile geliştirilmiş bir kule savunma (tower defense) oyunu.
Düşmanlar yolu izleyerek ilerler; oyuncu altın harcayarak kule yerleştirir, kuleleri yükseltir ve dalgalara karşı savunma yapar.

![Oyun menüsü](docs/menu.png)

## Oynanış

- Oyun **300 altın** ve **20 can** ile başlar.
- Her dalgada düşman sayısı, canı ve hızı artar.
- Düşman öldürerek altın kazanılır, kuleler yükseltilebilir.
- Can biterse oyun sona erer.

| Kule | Maliyet | Özellik |
|---|---|---|
| Ok Kulesi | 100 | Hızlı atış, düşük hasar |
| Top Kulesi | 250 | Alan hasarı, yavaş ama güçlü |
| Büyü Kulesi | 200 | Düşmanları yavaşlatır |
| Can Çalan Kule | 220 | Verdiği hasarla oyuncuya can kazandırır |

## Nesneye dayalı tasarım

- **Soyut sınıflar:** `Kule` ve `Projectile` ortak davranışı tanımlar; her kule ve mermi türü bunlardan türetilir.
- **Arayüzler:** `ISaldirilabilir` (saldırı) ve `IYukseltilebilir` (yükseltme) yetenekleri ayrı arayüzlerle tanımlanır.
- **Polimorfizm:** Her kule `Saldir()` ve `Ciz()` metotlarını kendine göre override eder; oyun döngüsü tüm kuleleri aynı listede tek tipte işler.

```
Kule (abstract) : ISaldirilabilir, IYukseltilebilir
├── OkKulesi
├── TopKulesi
├── BuyuKulesi
└── CanCalanKule

Projectile (abstract)
├── OkProjectile
├── TopProjectile
├── BuyuProjectile
└── CanCalanProjectile
```

## Çalıştırma

Gereksinim: .NET 8 SDK (Windows)

```bash
dotnet run --project Kule_Savunma_Oyunu.csproj
```

veya `Kule_Savunma_Oyunu.sln` dosyasını Visual Studio ile açıp çalıştırın.
