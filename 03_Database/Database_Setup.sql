-- BGT331 | Ceyda Şahin | SQL Server Express LocalDB
-- Önce sunucunun sistem veritabanına bağlanırız.
USE master;
GO
IF DB_ID(N'BGT331_University') IS NULL
    EXEC(N'CREATE DATABASE BGT331_University COLLATE Turkish_100_CI_AS');
GO
USE BGT331_University;
GO
-- Bağlam değişemezse başka bir veritabanına tablo eklemeyelim.
IF DB_NAME() <> N'BGT331_University' THROW 50001, N'Veritabanı seçilemedi.', 1;
SET XACT_ABORT ON;
BEGIN TRANSACTION;
-- İkinci çalıştırmada kullanıcı kayıtlarını ve değişikliklerini koru.
IF OBJECT_ID(N'dbo.Bolum', N'U') IS NULL
BEGIN
    -- IDENTITY anahtarı otomatik üretir. Bölüm kodu değişse de ilişkiler korunur.
    CREATE TABLE dbo.Bolum (
        BolumId int IDENTITY PRIMARY KEY,
        Kod nvarchar(15) NOT NULL UNIQUE CHECK (LEN(Kod)>0),
        Ad nvarchar(120) NOT NULL CHECK (LEN(Ad)>0)
    );

    -- Numarayı metin olarak tutarak baştaki sıfırları koruyoruz.
    CREATE TABLE dbo.Ogrenci (
        OgrenciId int IDENTITY PRIMARY KEY,
        Numara varchar(20) NOT NULL UNIQUE CHECK (LEN(Numara)>0 AND Numara NOT LIKE '%[^0-9]%'),
        Ad nvarchar(60) NOT NULL CHECK (LEN(Ad)>0),
        Soyad nvarchar(60) NOT NULL CHECK (LEN(Soyad)>0),
        Eposta nvarchar(150) NOT NULL CHECK (Eposta LIKE N'_%@_%._%'),
        Telefon varchar(15) NOT NULL CHECK (LEN(Telefon) BETWEEN 10 AND 15 AND Telefon NOT LIKE '%[^0-9]%'),
        KayitTarihi date NOT NULL CHECK (KayitTarihi <= CONVERT(date,GETDATE())),
        BolumId int NOT NULL REFERENCES dbo.Bolum(BolumId)
    );

    CREATE TABLE dbo.Akademisyen (
        AkademisyenId int IDENTITY PRIMARY KEY,
        SicilNo nvarchar(20) NOT NULL UNIQUE CHECK (LEN(SicilNo)>0),
        Ad nvarchar(60) NOT NULL CHECK (LEN(Ad)>0),
        Soyad nvarchar(60) NOT NULL CHECK (LEN(Soyad)>0),
        Eposta nvarchar(150) NOT NULL UNIQUE CHECK (Eposta LIKE N'_%@_%._%'),
        BolumId int NOT NULL REFERENCES dbo.Bolum(BolumId)
    );

    -- Dersin sabit bilgilerini dönemden ayırıyoruz.
    CREATE TABLE dbo.Ders (
        DersId int IDENTITY PRIMARY KEY,
        Kod nvarchar(20) NOT NULL UNIQUE CHECK (LEN(Kod)>0),
        Ad nvarchar(120) NOT NULL CHECK (LEN(Ad)>0),
        Akts tinyint NOT NULL CHECK (Akts BETWEEN 1 AND 60),
        BolumId int NOT NULL REFERENCES dbo.Bolum(BolumId)
    );

    -- Aynı ders farklı yıllarda başka bir akademisyenle açılabilir.
    CREATE TABLE dbo.DersAcimi (
        AcimId int IDENTITY PRIMARY KEY,
        DersId int NOT NULL REFERENCES dbo.Ders(DersId),
        AkademisyenId int NOT NULL REFERENCES dbo.Akademisyen(AkademisyenId),
        BaslangicYili smallint NOT NULL CHECK (BaslangicYili BETWEEN 1900 AND 9998),
        Donem nvarchar(5) NOT NULL CHECK (Donem IN (N'Güz',N'Bahar',N'Yaz')),
        Kontenjan smallint NOT NULL CHECK (Kontenjan>0),
        CONSTRAINT UQ_DersDonemi UNIQUE (DersId,BaslangicYili,Donem)
    );

    -- İptal işlemi notu olmayan kaydı siler. Yabancı anahtarlar zincirleme silmeyi engeller.
    CREATE TABLE dbo.DersKaydi (
        KayitId int IDENTITY PRIMARY KEY,
        OgrenciId int NOT NULL REFERENCES dbo.Ogrenci(OgrenciId),
        AcimId int NOT NULL REFERENCES dbo.DersAcimi(AcimId),
        CONSTRAINT UQ_TekKayit UNIQUE (AcimId,OgrenciId)
    );

    -- KayitId hem PK hem FK. Kayıtsız öğrenciye veya aynı kayda ikinci kez not eklenemez.
    CREATE TABLE dbo.SinavNotu (
        KayitId int PRIMARY KEY REFERENCES dbo.DersKaydi(KayitId),
        Vize tinyint NOT NULL CHECK (Vize BETWEEN 0 AND 100),
        FinalNotu tinyint NOT NULL CHECK (FinalNotu BETWEEN 0 AND 100)
    );

    -- Tamamen örnek veriler. N öneki Türkçe karakterleri korur.
    INSERT dbo.Bolum (Kod,Ad) VALUES (N'BGT',N'Bilgisayar Programcılığı'),(N'YBS',N'Yönetim Bilişim Sistemleri');
    INSERT dbo.Ogrenci (Numara,Ad,Soyad,Eposta,Telefon,KayitTarihi,BolumId) VALUES
        ('20260001',N'İpek',N'Öztürk',N'ipek@example.org','05000000001','20250901',1),
        ('20260002',N'Emre',N'Çelik',N'emre@example.org','05000000002','20250901',1),
        ('20260003',N'Duru',N'Şen',N'duru@example.org','05000000003','20250901',2);
    INSERT dbo.Akademisyen (SicilNo,Ad,Soyad,Eposta,BolumId) VALUES
        (N'A01',N'Deniz',N'Kaya',N'deniz@example.org',1),(N'A02',N'Ece',N'Akın',N'ece@example.org',2);
    INSERT dbo.Ders (Kod,Ad,Akts,BolumId) VALUES (N'BGT331',N'.NET Programlama I',5,1),(N'YBS201',N'Bilgi Sistemleri',4,2);
    INSERT dbo.DersAcimi (DersId,AkademisyenId,BaslangicYili,Donem,Kontenjan) VALUES
        (1,1,2026,N'Güz',25),(2,2,2026,N'Güz',20);
    INSERT dbo.DersKaydi (OgrenciId,AcimId) VALUES (1,1),(2,1),(3,2);
    INSERT dbo.SinavNotu (KayitId,Vize,FinalNotu) VALUES (1,50,80),(3,90,85);
END;
-- PERSISTED mevcut satırları da hesaplar ve sonucu fiziksel olarak saklar.
IF COL_LENGTH(N'dbo.SinavNotu', N'BasariPuani') IS NULL
    ALTER TABLE dbo.SinavNotu ADD BasariPuani AS
        (CONVERT(decimal(5,2), Vize * 0.40 + FinalNotu * 0.60)) PERSISTED;
COMMIT;
GO
-- Kayıt eklenirken veya kapasite düşürülürken kontenjan korunur.
CREATE OR ALTER TRIGGER dbo.KayitKontrol ON dbo.DersKaydi AFTER INSERT,UPDATE AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM dbo.DersAcimi a WITH (UPDLOCK,HOLDLOCK)
        WHERE a.AcimId IN (SELECT AcimId FROM inserted)
        AND a.Kontenjan < (SELECT COUNT(*) FROM dbo.DersKaydi k WITH (HOLDLOCK) WHERE k.AcimId=a.AcimId))
        THROW 50002, N'Ders kontenjanı dolu.', 1;
END;
GO
CREATE OR ALTER TRIGGER dbo.KapasiteKontrol ON dbo.DersAcimi AFTER UPDATE AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM inserted i WHERE i.Kontenjan <
        (SELECT COUNT(*) FROM dbo.DersKaydi k WITH (HOLDLOCK) WHERE k.AcimId=i.AcimId))
        THROW 50003, N'Kontenjan mevcut kayıt sayısından az olamaz.', 1;
END;
GO
-- İlk kurulumda sırasıyla 3, 2, 3 ve 2 beklenir.
SELECT DB_NAME() AS Veritabani, (SELECT COUNT(*) FROM dbo.Ogrenci) AS Ogrenci,
    (SELECT COUNT(*) FROM dbo.Ders) AS Ders, (SELECT COUNT(*) FROM dbo.DersKaydi) AS Kayit,
    (SELECT COUNT(*) FROM dbo.SinavNotu) AS NotSayisi;
