gemini gravity ile yapıldı.
Aşağıda yazdığım hedeflerimin çoğunu tamamladım. Amacım giriş-çıkışların ve mesailerin düzgün hesaplanması; işverenin çalışanın hakkını eksiksiz verebilmesi ve şeffaf puantaj takibi yapabilmesidir.

# ZKTeco PDKS Enterprise (`zktecopdksopensource`)

**Hazır Sürümü İndir:** [GitHub Releases — dist.zip (`x86`, `x64`, `ARM64`, `AnyCPU`)](https://github.com/said19605353gemini-cell/zktecopdksopensource/releases/tag/release)

---

## 🌟 Öne Çıkan Temel Özellikler

### 1. ⚡ Büyük Veri, Hızlı Açılış & Yüksek Performans Mimarisi (1.000+ Personel & 200.000+ Log)
- **Hızlı Başlatma:** Açılış sırasında tekrarlanan hesaplamalar kaldırılarak uygulama çok daha hızlı açılacak şekilde optimize edilmiştir.
- **UI Sanallaştırma (Virtualization):** On binlerce satır veri ekranda listelenirken RAM ve işlemciyi tüketmez; yalnızca ekranda görünen satırları dinamik olarak çizer.
- **İsteğe Göre Elle Belirlenebilen Sayfalama (Pagination):**
  - **Puantaj & Mesai Raporu**, **Ham Geçiş Hareketleri**, **Personel Bilgi & Özet Paneli** ve **Personel Özlük** pencerelerinin tamamında sayfa başına listelenecek kayıt adedini (`50`, `200`, `1000` vb.) elinizle belirleyebilirsiniz.
  - Sayfalar arası hızlı geçiş butonları (`« ‹ [1] [2] [3] › »`) ile anında sayfa sayfa gezinebilirsiniz.
- **Lazy Loading (Sekme Bazlı Yükleme):** Yalnızca aktif sekmenin verileri hesaplanır ve tabloya aktarılır; arayüz kilitlenmez.

### 2. 🕒 Gelişmiş Mesai, Serbest Mola, Gece/Gündüz & Vardiya Motoru
- **Gece ve Gündüz Ayrımı:** Gece saat `24:00` öncesi (`12 Öncesi Çalışma`) ve sonrası (`12 Sonrası Gece`) yapılan çalışmalar yasal mevzuata uygun şekilde otomatik ayrıştırılır.
- **3'lü Ayrıntılı Mesai Ayrımı:**
  - Sabah Mesaisi (erken geliş kurallı)
  - Akşam Mesaisi
  - Gece Vardiyası Mesaisi
- **Esnek Serbest Mola Takibi (Gün İçi Ara Giriş-Çıkış):**
  - Çalışanlar vardiyada tanımlanan mola hakkını (ör. 60 dk) **gün içinde diledikleri saatlerde parça parça** (ör. `10:15-10:30`, `13:30-14:00`, `15:30-15:45` vb.) cihaza giriş-çıkış basarak harcayabilir.
  - Sistem tüm ara çıkış-dönüş sürelerini otomatik toplayarak **Fiili Mola (dk)** ve varsa **Mola Aşımı (dk)** değerini hesaplar ve net çalışmadan düşer.
  - Gün içinde hiç mola basışı yapılmasa dahi tanımlı vardiya mola süresi otomatik olarak düşülür.
- **Cumartesi, Pazar ve Resmi Tatil Mesaileri:** Hafta içi, hafta sonu ve resmi tatil çalışmaları özel çarpanlarla (`1.5x`, `2.0x` vb.) hakediş mesaisine dönüştürülür; günlük, haftalık ve aylık fazla mesai limitleri uygulanır.
- **Tolerans, Geç Kalma & Erken Çıkma:** Dakika bazında tolerans aşımı, geç kalma ve eksik çalışma otomatik raporlanır.

### 3. ⚠️ Hatalı & Düzensiz Basım Tespit Merkezi
- Sabah basıp akşam basmayı unutanlar, tek basım yapıp çıkanlar, aşırı geç kalanlar ve erken çıkanlar ayrı kırmızı takip penceresinde listelenir.
- Tür ve tarih bazında filtrelenebilir ve tek tıkla Excel raporuna aktarılabilir.

### 4. 📊 Esnek Excel Raporlama & Bulut Depolama Aktarımı (Google Drive / OneDrive)
- **Sekme Sekme mi? Düz Liste mi?:** Bordro ve Gün Gün Puantaj Excel çıktısı alırken seçim penceresi sunulur:
  - **Personel Bazında Sekme Sekme:** Her personelin aylık hareketleri kendi adına açılmış ayrı Excel sekmesinde düzenli puantaj kartı olarak oluşturulur.
  - **Düz (Tek Sayfa):** Tüm personellerin dökümü tek sayfada satır satır sunulur.
- **Google Drive & OneDrive Entegrasyonu:** Excel dosyasını kaydederken aynı anda yüklü **Google Drive** veya **OneDrive** klasörü altındaki `ZKTeco_PDKS_Raporlari` dizinine otomatik kopyalama seçeneği sunar.
- **Dosya Kilitlenme Koruması:** Hedef Excel dosyası o anda açıkken üzerine yazma denenirse uygulama çökmez; kullanıcıya dosyayı kapatması için anlaşılır uyarı gösterir.

### 5. 🌐 Tam Çoklu Dil & Uluslararası Saat / Tatil Entegrasyonu (9 Dil)
- **Desteklenen 9 Dil:** Türkçe, İngilizce, Almanca, Rusça, Arapça, Kürtçe, Çince, İspanyolca ve Fransızca.
- **Tam Arayüz Yerelleştirmesi:** Ana pencerenin yanı sıra **Personel Özlük**, **Grup & Statü Yönetimi**, **Mesai Kuralları**, **Vardiya Çizelgesi**, **Düzensiz Basımlar**, **Excel Aktarım Seçenekleri**, **Cihaz & Saat Ayarları** ve **Yardım** pencereleri dâhil tüm etiketler, doğrulama tipleri, işlem yönleri ve uyarılar seçilen dile anlık uyum sağlar.
- **Canlı İnternet Saati & Resmi Tatil Senkronizasyonu:** Seçilen ülkenin (`Nager.Date API`) resmi tatil takvimi internetten çekilerek puantaja entegre edilir; ZKTeco cihazının saati canlı internet saatiyle eşitlenebilir.

### 6. 👥 Personel Özlük, Grup & Taşeron Yönetimi
- T.C. Kimlik No, RFID Kart No, şahsi/firma telefonu, şirket, şube, departman, birim, unvan, işe giriş/ayrılış tarihleri ve çalışma durumu (`Aktif` / `Pasif` / `İzinli`) takibi.
- Kadrolu, taşeron, sözleşmeli, stajyer veya ziyaretçi statüleriyle departman/şantiye bazında gruplama ve cihazdan personel bilgilerini senkronize etme.

### 7. 🚀 Çoklu Platform & Temiz Dağıtım Yapısı
- **Mimari Paketleri:** `x86` (tüm ZKTeco Standalone SDK sürücüleriyle tam uyumlu), `x64`, `ARM64` ve `AnyCPU` (`Prefer32Bit`) için hazır derlenmiş Release paketleri.
- **Temiz Klasör Düzeni:** Kök dizinde yalnızca `ZkPdksApp.exe` ve `ZkPdksApp.exe.config` bulunur; tüm yönetilen ve ZKTeco SDK DLL bağımlılıkları `dller/` klasöründe muhafaza edilir.

---

<img width="1367" height="814" alt="image" src="https://github.com/user-attachments/assets/1b96c7cb-751e-4b40-a342-db6b350a5958" />

<img width="1367" height="817" alt="image" src="https://github.com/user-attachments/assets/86ab77f9-9a5c-4903-840c-84037ec4b554" />
