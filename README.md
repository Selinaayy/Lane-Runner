# Lane Runner

3 şeritli, Subway Surfers tarzı sonsuz koşu oyunu. Unity 2022.3 LTS ile geliştirilmiştir.

## Özellikler

- 3 şerit arasında kaydırma / ok tuşları ile geçiş
- Polis engelleri ve çarpışma sistemi
- Özel araba modeli (kırmızı gövde, beyaz camlar, siyah tekerlekler)
- Egzoz dumanı efekti
- URP (Universal Render Pipeline) ile modern görünüm

## Gereksinimler

- [Unity Hub](https://unity.com/download) + **Unity 2022.3 LTS** (2022.3.62f3 önerilir)

## Kurulum

1. Depoyu klonlayın veya indirin.
2. Unity Hub → **Add** → proje klasörünü seçin (`LaneRunner`).
3. Unity projeyi açtığında gerekli paketler otomatik yüklenecektir.
4. Boş bir sahne açın ve **Play**'e basın — oyun `RunnerBootstrap` ile çalışma anında kurulur.

## Editor menüleri

Unity üst menüsünden **Lane Runner**:

| Menü | Açıklama |
|------|----------|
| Setup Scene | Sahneyi oyun için hazırlar |
| Fix Render Pipeline | URP ayarlarını onarır (pembe materyal sorunu) |
| Rebuild Road | Yolu yeniden oluşturur |
| Setup Car Model | Araba prefab ve materyallerini kurar |
| Fix Missing Scripts | Eksik script referanslarını temizler |
| Add Road Trees | Yol kenarı ağaçları ekler |

## Kontroller

- **A / Sol ok** — sol şerit
- **D / Sağ ok** — sağ şerit

## Proje yapısı

```
Assets/
  Scripts/          Oyun mantığı (oyuncu, yol, engeller, araba)
  Editor/           Kurulum ve onarım araçları
  Resources/        Materyaller ve araba prefab'ı
  source/           Orijinal araba modeli ve dokular
```

## Lisans

Bu proje eğitim / kişisel kullanım içindir. Üçüncü taraf varlıklar (ör. ağaç paketi) kendi lisanslarına tabidir.
