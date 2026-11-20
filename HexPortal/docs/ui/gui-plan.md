# HexPortal — GUI değerlendirmesi ve plan (taslak, onay bekliyor)

> Durum: **Yalnızca plan.** Kullanıcı onaylamadan hiçbir GUI değişikliği uygulanmaz. Taslak görüntü: `docs/ui/gui-mockup.html`.
> Kaynaklar: Kullanıcının paylaştığı 4 örnek (Faeria; "Sionnach" adlı altıgen taktik oyunu; mobil altıgen RPG; koloni/kart oyunu) ve HexPortal v4.0 arayüzü (kompakt köşe çipleri, başparmak bölgesinde aksiyonlar, 3 gruplu el, sol bilgi paneli, birim üstü etiketler).

## 1. Örneklerin artıları ve eksileri

| Örnek | İyi olanlar (alınacak) | Zayıf olanlar (kaçınılacak) |
|---|---|---|
| **Faeria** | İki oyuncu kimliği net: rakip sol üst, oyuncu sol alt, yuvarlak portre + büyük sayılar (Can, kaynak). Tahta ortada, çevresi sahne ile çerçeveli. Kart detayı sağda büyük. Aksiyon/deste düğmesi sağ altta tek büyük daire | El tahtanın altına fazla biniyor. Süsleme yoğun, küçük ekranda kalabalık |
| **Sionnach (hex taktik)** | Seçili birim (sol alt) ve hedef (sağ üst) portreleri: Can ve Saldırı büyük ikonlu. Birim üstünde sadece **Can + Saldırı** küçük rozet. Alt ortada **talimat satırı** ("Saldıracak hedef seç"). Büyük, net onay butonu sağ altta. Kilitli/erişilmez karolar soluk | Sol taraftaki uzun metin listesi; yatay ekranda alan yiyor |
| **Mobil hex RPG** | Tahta ekranın neredeyse tamamı. Üstte birim sırası portreleri (Can sayılı). Yetenek butonları sağ altta başparmak yayında (radyal). Sade | Savaş günlüğü çok küçük metin. Portre şeridi 2 oyunculu oyunda gereksiz |
| **Koloni kart oyunu** | Kaynaklar sol üstte tek kompakt şerit (ikon + sayı). **Hedefler paneli** (görevler) ilerleme çubuklarıyla, açılır/kapanır. Turu bitir = ayırt edici büyük altıgen buton. El yelpazesi altta, kartlar büyük ve okunur | Hedefler paneli açıkken tahtanın çoğunu kapatıyor. Kart metni fazla |

## 2. HexPortal v4.0 arayüzü: artılar ve eksiler

| Alan | Artı | Eksi (kullanıcı geri bildirimleri dahil) |
|---|---|---|
| Genel düzen | Köşelerde kompakt bilgi, başparmak bölgesinde aksiyonlar, safe area | Oyuncu ve rakip kimliği belirsiz; "kim ne durumda" tek bakışta okunmuyor |
| Kaynaklar | Mana ve Enerji ayrı renk | Göstergeler hâlâ kaba; kaynakların ne işe yaradığı görsel olarak bağlanmıyor |
| El | 3 grup (tuzak / karakter / buff-debuff) | Kartlar tahtanın alt sırasını kapatıyor; maliyet ve tür hızlı okunmuyor |
| Pazar / kart çekme | "Kart çek" çağrısı, el dolu uyarısı | Pazar 2×2 küçük kare; kartı görmeden seçiliyor; nereden çekildiği anlaşılmıyor |
| Birim bilgisi | Can çubuğu, Saldırı/menzil rozetleri, seçim modunda gizleme | Yan yana birimlerde etiketler üst üste biniyor; rozetler tahta karolarıyla yarışıyor |
| Bilgi paneli | Kart/birim detayı var | Solda; oyuncu plakası ve görevlerle çakışıyor |
| Talimat / akış | Bildirim şeritleri | "Şimdi ne yapmalıyım" satırı yok (Sionnach'taki gibi) |
| Görevler / Portal | Görev paneli, Portal açılış efekti | Görev ilerlemesi ve Portal/Taşıyıcı durumu sürekli görünmüyor |
| Atmosfer | Okunur gri kutu | Tahta boşlukta yüzüyor; çerçeve/sahne yok (M8 sanat aşaması) |

## 3. Değerlendirme notu

- **Mevcut GUI: 5/10.** İşlevsel ve dokunmatik açıdan doğru temeller (safe area, başparmak bölgesi, 48 dp) var. Ama hiyerarşi zayıf: Oyuncu kimliği, durum (kule, görev, Portal) ve "sıradaki adım" ilk bakışta okunmuyor. El ve birim etiketleri tahtayla yarışıyor.
- Örneklerin ortak dersi: **(1)** iki oyuncu plakası köşelerde, **(2)** tahta büyük ve merkezde, **(3)** birim üstünde yalnızca Can + Saldırı rozeti, **(4)** bağlamsal talimat satırı, **(5)** tek büyük, ayırt edici "Turu Bitir", **(6)** detay paneli sağda.

## 4. Önerilen yerleşim (yatay, 1920×1080 referans)

1. **Sol üst — Rakip plakası:** yuvarlak avatar, kule Canı (büyük), el sayısı, görev ✓/✗ noktaları, Portal durumu ikonu (kapalı / açık / Taşıyıcı yolda).
2. **Üst orta — Tur şeridi:** Raunt, kimin turu, süre (çentikten uzak), olay duyurusu bu şeridin altında küçük bayrak.
3. **Sağ üst — Sistem:** küçük duraklat düğmesi + olay günlüğü düğmesi (açılır, varsayılan kapalı).
4. **Sol alt — Oyuncu plakası:** avatar, kule Canı, **Mana ve Enerji iki yuvarlak sayaç**, altında görev ilerleme çubukları (3 küçük çubuk; dokununca görev paneli açılır).
5. **Alt orta — El:** yelpaze, gruplar arasında ince ayraç (tuzak | karakter | buff-debuff). Kartlar yarı boyutta durur, dokununca büyür. Seçim modunda el aşağı kayar.
6. **Alt orta, elin üstü — Talimat satırı:** "Kart çek", "Bir birim seç", "Hedef seç", "Taşıyıcı Portal'a ilerlemeli" gibi tek satır.
7. **Sağ alt — Aksiyon kümesi:** büyük altıgen **Turu Bitir**; yanında **Pazar** düğmesi (deste ikonu + "Kart çek"), dokununca 3 açık kart büyük kart olarak açılır (+ "Yenile 1 Mana").
8. **Sağ kenar — Detay paneli:** seçili birim/kart, Sionnach tarzı: portre, Can ve Saldırı büyük, menzil/hareket, buff/debuff ve kalan tur. Hedef seçerken hedefin özeti de buraya gelir ("Okçun 25 → hedef 80 Can").
9. **Birim üstü:** yalnızca karo tabanında iki küçük rozet (Can daire, Saldırı çip) + takım renkli halka; buff/debuff tek küçük ikon. Ayrıntı detay panelinde.
10. **Görsel dil:** yuvarlak plakalar, tek ikon seti, büyük sayılar, az metin. Oyuncu mavi, rakip kırmızı; Mana mavi, Enerji sarı. Tahtanın çevresi M8'de sahneyle çerçevelenir; şimdilik koyu vinyet.

## 5. Uygulama planı (onaydan sonra, 3 küçük adım)

1. **Plakalar ve tur şeridi** (1–4): Rakip ve oyuncu plakaları, tur şeridi, sistem düğmeleri. Mevcut verilerle, Core değişikliği yok.
2. **El, talimat satırı, aksiyon kümesi** (5–7): Pazar çekmecesi, büyük Turu Bitir, talimat satırı (mevcut InputMode durumundan).
3. **Detay paneli ve birim rozetleri** (8–9): Sağ panel; birim etiketleri sadeleştirilir, çakışma sorunu çözülür.
Her adım sonunda regresyon süiti + ekran görüntüsü + kullanıcı build. Sanat (M8) bu düzenin üstüne giydirilir; yerleşim değişmez.

## 6. Kullanıcıya sorular

- Detay paneli **sağa** taşınsın mı? (Önerim: evet; sol alt oyuncu plakasına ayrılıyor.)
- Avatar yerine şimdilik kule ikonu mu kullanılsın? (Önerim: evet; M8'de karakter/komutan portresi.)

## Uygulama kuralları (kullanıcı geri bildirimi, 2026-11-20)
- **Önizleme paneli sağda**, tüm öğeler için **sabit boyut** ve iç boşluk (padding). İçerik kısa da olsa panel küçülmez.
- **Önizleme modeli otomatik sığdırılır:** model sınır kutusuna (bounds) göre ölçeklenip ortalanır; kule gibi uzun ya da efekt gibi geniş modeller taşmaz. Yeni model eklerken elle ölçek verilmez.
- **Pazar:** butonu yalnızca paneli açar/kapatır (yenilemez); panel dışına dokunmak paneli kapatır ve alttaki öğeyi tetiklemez. Kör çekiş, ters dönmüş kapalı bir kart olarak gösterilir. Pazar tur başında yenilenir.
- **Profiller:** avatar yerine kule ikonu. Rakibin isim etiketi kartın altında, oyuncununki üstünde. Sırası gelenin profili animasyonla büyür.
- **Mana ve Enerji** her yerde (profil, kart maliyeti) ikon + renk ile gösterilir; yalnız renge güvenilmez.
- **Birim etiketi:** Can barının sağında Can değeri; Saldırı çipi kalır.
- Konumlandırılmış her HUD öğesi açıkça konumlanmalı (prototipte konumsuz ipucu satırı sol üstte boş bir bar gibi görünüyordu).
