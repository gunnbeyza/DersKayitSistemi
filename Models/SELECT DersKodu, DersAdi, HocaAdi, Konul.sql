SELECT DersKodu, DersAdi, HocaAdi, Konular, OnKosulKodu
FROM Dersler;
UPDATE Dersler SET HocaAdi = 'Dr. Öğr. Üyesi Sultan Seven', Konular = 'Sınıf ve nesne yapısı|Kalıtım ve çok biçimlilik|Arayüz ve koleksiyonlar', OnKosulKodu = 'YBS101' WHERE DersKodu = 'YBS201';
UPDATE Dersler SET HocaAdi = 'Dr. Öğr. Üyesi Beyza Gün', Konular = 'İlişkisel veritabanı modeli|Normalizasyon|SQL sorgu ve işlem mantığı', OnKosulKodu = '' WHERE DersKodu = 'YBS203';
UPDATE Dersler SET HocaAdi = 'Doç. Dr. Zeynep Çarıkçı', Konular = 'Temel algoritma tasarımı|Doğrusal ve ağaç veri yapıları|Zaman ve bellek analizi', OnKosulKodu = 'YBS203' WHERE DersKodu = 'YBS205';
UPDATE Dersler SET HocaAdi = 'Dr. Öğr. Üyesi Serra Koç', Konular = 'Gereksinim analizi|İş süreç modelleme|Sistem mimarisi ve diyagramlar', OnKosulKodu = '' WHERE DersKodu = 'YBS207';
UPDATE Dersler SET HocaAdi = 'Öğr. Gör. Neva Özaltun', Konular = 'Sayfa yapısı ve stil düzeni|İstemci-sunucu akışı|Dinamik web sayfaları', OnKosulKodu = 'YBS201' WHERE DersKodu = 'YBS209';
UPDATE Dersler SET HocaAdi = 'Dr. Öğr. Üyesi Muhammed Talha', Konular = 'Mobil ekran yerleşimi|Sayfa geçişleri ve durum yönetimi|Yerel veri saklama', OnKosulKodu = 'YBS209' WHERE DersKodu = 'YBS211';
UPDATE Dersler SET HocaAdi = 'Dr. Öğr. Üyesi Barış Elmalı', Konular = 'Denetimli ve denetimsiz öğrenme|Temel modeller|Eğitim ve değerlendirme', OnKosulKodu = 'YBS205' WHERE DersKodu = 'YBS213';
UPDATE Dersler SET HocaAdi = 'Öğr. Gör. Emirhan Alper Yılmaz', Konular = 'Temel güvenlik ilkeleri|Yaygın saldırı türleri|Kimlik doğrulama ve savunma', OnKosulKodu = '' WHERE DersKodu = 'YBS215';