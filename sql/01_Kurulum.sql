-- G02 - Araç Kiralama Sistemi
-- MySQL 8+ Veritabanı Kurulum ve Örnek Veri Betiği

CREATE TABLE IF NOT EXISTS Araclar (
    AracId INT NOT NULL AUTO_INCREMENT,
    Plaka VARCHAR(20) NOT NULL,
    Marka VARCHAR(50) NOT NULL,
    Model VARCHAR(50) NOT NULL,
    GunlukUcret DECIMAL(10,2) NOT NULL,
    MusaitMi TINYINT(1) NOT NULL DEFAULT 1,
    PRIMARY KEY (AracId),
    UNIQUE KEY uq_araclar_plaka (Plaka)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS Musteriler (
    MusteriId INT NOT NULL AUTO_INCREMENT,
    AdSoyad VARCHAR(100) NOT NULL,
    Telefon VARCHAR(20) DEFAULT NULL,
    EhliyetYili INT NOT NULL,
    EhliyetNo VARCHAR(30) DEFAULT NULL,
    EhliyetSonTarihi DATE DEFAULT NULL,
    ToplamHasarBorcu DECIMAL(10,2) NOT NULL DEFAULT 0,
    PRIMARY KEY (MusteriId),
    UNIQUE KEY uq_musteri_ehliyetno (EhliyetNo)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS Kiralamalar (
    KiralamaId INT NOT NULL AUTO_INCREMENT,
    AracId INT NOT NULL,
    MusteriId INT NOT NULL,
    BaslangicTarihi DATETIME NOT NULL,
    BitisTarihi DATETIME DEFAULT NULL,
    GunlukUcret DECIMAL(10,2) NOT NULL DEFAULT 0,
    ToplamUcret DECIMAL(10,2) DEFAULT NULL,
    HasarSeviyesi INT NOT NULL DEFAULT 0,
    HasarBedeli DECIMAL(10,2) NOT NULL DEFAULT 0,
    AktifMi TINYINT(1) NOT NULL DEFAULT 1,
    PRIMARY KEY (KiralamaId),
    KEY idx_kiralamalar_arac (AracId),
    KEY idx_kiralamalar_musteri (MusteriId),
    CONSTRAINT fk_kiralamalar_arac FOREIGN KEY (AracId) REFERENCES Araclar (AracId),
    CONSTRAINT fk_kiralamalar_musteri FOREIGN KEY (MusteriId) REFERENCES Musteriler (MusteriId)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Örnek Başlangıç Verileri
INSERT IGNORE INTO Araclar (Plaka, Marka, Model, GunlukUcret, MusaitMi) VALUES
    ('16 TST 001', 'Renault', 'Clio', 1500.00, 1),
    ('34 TST 002', 'Mercedes', 'E200', 5000.00, 1);

INSERT IGNORE INTO Musteriler (AdSoyad, Telefon, EhliyetYili, EhliyetNo, EhliyetSonTarihi, ToplamHasarBorcu) VALUES
    ('Ahmet Yilmaz', '0500 000 00 01', 2020, 'EH10001', '2030-12-31', 0.00),
    ('Ayse Demir', '0500 000 00 02', 2025, 'EH10002', '2035-12-31', 0.00);

