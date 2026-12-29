# HotelManagement API

## Proje Hakkında

HotelManagement, otel misafirlerinin oda servisi, temizlik ve teknik destek taleplerini oluşturabildiği bir Web API projesidir. Personeller bu talepleri görüntüleyebilir, yönetebilir ve durumlarını güncelleyebilir. SignalR sayesinde misafirler talepleriyle ilgili gelişmeleri anlık olarak takip edebilir.

## 1. Entity (Varlık)

Projenin ana varlığı **Request (Talep)** sınıfıdır.

Request varlığında şu bilgiler tutulur:

- Id: Talebin benzersiz numarası.
- GuestId: Talebi oluşturan misafirin numarası.
- GuestName: Misafirin adı.
- RoomNumber: Oda numarası.
- RequestType: Talep türü (Temizlik, Teknik Destek veya İkram).
- Description: Talep açıklaması.
- Status: Talebin mevcut durumu.
- CreatedAt: Talebin oluşturulma tarihi.

Bir talebe ait birden fazla işlem geçmişi kaydı bulunabilir. Bu nedenle **RequestHistory** sınıfı ile bire-çok (1-N) ilişki kurulmuştur. İşlem geçmişinde açıklama ve oluşturulma tarihi tutulur.

## 2. Role (Roller)

Sistemde iki kullanıcı rolü bulunmaktadır:

**Guest (Misafir):**
- Kayıt olabilir ve giriş yapabilir.
- Kendi adına talep oluşturabilir.
- Yalnızca kendi taleplerini görüntüleyebilir.
- Kendi taleplerine ait gelişmeleri takip edebilir.

**Staff (Personel):**
- Sisteme giriş yapabilir.
- Bütün talepleri listeleyebilir.
- Taleplerin durumlarını güncelleyebilir.
- Taleplere işlem geçmişi ekleyebilir.
- Talepleri silebilir.

Misafirlerin başka misafirlerin taleplerine erişmesi engellenmiştir.

## 3. State (Durumlar)

Talepler üç temel durumdan geçer:

1. **Beklemede:** Talep oluşturulmuştur ve işlem beklemektedir.
2. **İşlem devam ediyor:** Personel talep üzerinde çalışmaktadır.
3. **Tamamlandı:** Talep sonuçlandırılmıştır.

Geçerli durum geçişleri sırasıyla Beklemede → İşlem devam ediyor → Tamamlandı şeklindedir. Bu sıralama dışındaki geçersiz durum geçişleri sistem tarafından reddedilir.

## 4. Validation / Business Rules (Doğrulama ve İş Kuralları)

Sistemde aşağıdaki doğrulama ve iş kuralları uygulanır:

- Talep türü boş bırakılamaz.
- Talep türü yalnızca Temizlik, Teknik Destek veya İkram olabilir.
- Talep açıklaması boş bırakılamaz ve en az 10 karakter olmalıdır.
- Talep açıklaması en fazla 500 karakter olabilir.
- Bir misafir, aynı türde tamamlanmamış bir talebe sahipken aynı türde yeni bir talep oluşturamaz.
- Sayfalama işlemlerinde sayfa numarası ve sayfa boyutu geçerli olmalıdır.

Bu kurallar sayesinde hatalı ve tekrarlanan taleplerin oluşturulması önlenir.

## 5. Event (Olaylar)

Sistemde gerçek zamanlı bildirim gerektiren olaylar bulunmaktadır.

Örneğin:
- Misafir yeni bir talep oluşturduğunda talep sisteme kaydedilir.
- Personel talebin durumunu değiştirdiğinde ilgili misafire SignalR üzerinden bildirim gönderilir.
- Personel talebe yeni bir işlem geçmişi eklediğinde ilgili talep grubundaki kullanıcılara anlık bildirim gönderilir.

SignalR bağlantılarında kullanıcı kimliği doğrulanır. Kullanıcılar yalnızca erişim yetkileri bulunan talep gruplarına katılabilir.

Talep grupları `request-{id}` biçiminde oluşturulur. Misafir yalnızca kendisine ait talebin grubuna katılabilir; personel ise yetkili personel rolüyle talep gruplarına erişebilir.
