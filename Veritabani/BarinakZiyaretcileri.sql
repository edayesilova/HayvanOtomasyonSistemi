-- Hayvan Barınağı Otomasyon Sistemi veritabanı (tablolar ve örnek veriler)
-- Önce SSMS'te: CREATE DATABASE BarinakZiyaretcileri  komutunu çalıştırın, sonra bu dosyayı çalıştırın.
-- Deneme girişi: kullanıcı adı demo, şifre 1234
USE [BarinakZiyaretcileri]
GO
/****** Object:  Table [dbo].[Bagislar]    Script Date: 17.12.2026 14:49:43 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Bagislar](
	[BagisId] [int] IDENTITY(1,1) NOT NULL,
	[BagisTipi] [nvarchar](20) NOT NULL,
	[Tutar] [decimal](10, 2) NOT NULL,
	[Tarih] [datetime] NULL,
PRIMARY KEY CLUSTERED 
(
	[BagisId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Hayvanlar]    Script Date: 17.12.2026 14:49:44 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Hayvanlar](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Irk] [nvarchar](50) NOT NULL,
	[Yas] [int] NOT NULL,
	[Aciklama] [nvarchar](200) NULL,
	[GorselYolu] [nvarchar](250) NOT NULL,
	[AsiDurumu] [nvarchar](50) NULL,
	[Kisirlastirma] [bit] NULL,
	[SaglikDurumu] [nvarchar](100) NULL,
	[Cinsiyet] [nvarchar](20) NULL,
	[Kilo] [decimal](5, 2) NULL,
	[TurDurumu] [nvarchar](20) NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[KayipIlanlari]    Script Date: 17.12.2026 14:49:44 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[KayipIlanlari](
	[HayvanAdi] [nvarchar](50) NOT NULL,
	[Turu] [nvarchar](30) NOT NULL,
	[Yas] [int] NOT NULL,
	[Renk] [nvarchar](30) NOT NULL,
	[Cinsiyet] [nvarchar](10) NOT NULL,
	[KaybolduguIl] [nvarchar](50) NOT NULL,
	[KayipTarihi] [date] NOT NULL,
	[IlanAciklamasi] [nvarchar](500) NULL,
	[GorselYolu] [nvarchar](250) NULL,
	[IlanOlusturmaTarihi] [datetime] NULL,
	[Ilce] [nvarchar](50) NULL
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Kullanicilar]    Script Date: 17.12.2026 14:49:44 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Kullanicilar](
	[Ad] [nchar](50) NULL,
	[Soyad] [nchar](50) NULL,
	[TC] [nchar](11) NOT NULL,
	[Telefon] [nchar](20) NULL,
	[Mail] [nchar](100) NULL,
	[Adres] [nchar](100) NULL,
	[DogumTarihi] [nchar](2) NULL,
	[AylikGelir] [decimal](18, 0) NULL,
	[KullaniciAdi] [nvarchar](50) NULL,
	[Sifre] [nvarchar](50) NULL,
 CONSTRAINT [PK_Kullanicilar] PRIMARY KEY CLUSTERED 
(
	[TC] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
SET IDENTITY_INSERT [dbo].[Bagislar] ON 

INSERT [dbo].[Bagislar] ([BagisId], [BagisTipi], [Tutar], [Tarih]) VALUES (1, N'Tek Seferlik', CAST(500.00 AS Decimal(10, 2)), CAST(N'2025-12-31T12:51:44.683' AS DateTime))
INSERT [dbo].[Bagislar] ([BagisId], [BagisTipi], [Tutar], [Tarih]) VALUES (2, N'Tek Seferlik', CAST(1500.00 AS Decimal(10, 2)), CAST(N'2025-12-31T12:52:48.730' AS DateTime))
INSERT [dbo].[Bagislar] ([BagisId], [BagisTipi], [Tutar], [Tarih]) VALUES (3, N'Tek Seferlik', CAST(1000.00 AS Decimal(10, 2)), CAST(N'2026-01-04T13:51:25.603' AS DateTime))
INSERT [dbo].[Bagislar] ([BagisId], [BagisTipi], [Tutar], [Tarih]) VALUES (4, N'Tek Seferlik', CAST(1500.00 AS Decimal(10, 2)), CAST(N'2026-01-04T13:52:31.363' AS DateTime))
INSERT [dbo].[Bagislar] ([BagisId], [BagisTipi], [Tutar], [Tarih]) VALUES (5, N'Tek Seferlik', CAST(500.00 AS Decimal(10, 2)), CAST(N'2026-01-05T10:35:44.453' AS DateTime))
INSERT [dbo].[Bagislar] ([BagisId], [BagisTipi], [Tutar], [Tarih]) VALUES (6, N'Aylık', CAST(400.00 AS Decimal(10, 2)), CAST(N'2026-01-05T13:06:03.443' AS DateTime))
INSERT [dbo].[Bagislar] ([BagisId], [BagisTipi], [Tutar], [Tarih]) VALUES (1006, N'Tek Seferlik', CAST(1000.00 AS Decimal(10, 2)), CAST(N'2026-01-09T13:35:51.833' AS DateTime))
INSERT [dbo].[Bagislar] ([BagisId], [BagisTipi], [Tutar], [Tarih]) VALUES (1007, N'Tek Seferlik', CAST(1000.00 AS Decimal(10, 2)), CAST(N'2026-01-09T15:29:56.100' AS DateTime))
INSERT [dbo].[Bagislar] ([BagisId], [BagisTipi], [Tutar], [Tarih]) VALUES (1008, N'Tek Seferlik', CAST(500.00 AS Decimal(10, 2)), CAST(N'2026-01-09T15:51:12.067' AS DateTime))
INSERT [dbo].[Bagislar] ([BagisId], [BagisTipi], [Tutar], [Tarih]) VALUES (1009, N'Tek Seferlik', CAST(1000.00 AS Decimal(10, 2)), CAST(N'2026-01-10T14:32:03.983' AS DateTime))
INSERT [dbo].[Bagislar] ([BagisId], [BagisTipi], [Tutar], [Tarih]) VALUES (1010, N'Tek Seferlik', CAST(1000.00 AS Decimal(10, 2)), CAST(N'2026-01-11T18:29:56.677' AS DateTime))
INSERT [dbo].[Bagislar] ([BagisId], [BagisTipi], [Tutar], [Tarih]) VALUES (1011, N'Tek Seferlik', CAST(6098.00 AS Decimal(10, 2)), CAST(N'2026-01-11T18:42:42.390' AS DateTime))
INSERT [dbo].[Bagislar] ([BagisId], [BagisTipi], [Tutar], [Tarih]) VALUES (1012, N'Aylık', CAST(900.00 AS Decimal(10, 2)), CAST(N'2026-01-11T18:44:34.890' AS DateTime))
INSERT [dbo].[Bagislar] ([BagisId], [BagisTipi], [Tutar], [Tarih]) VALUES (1013, N'Aylık', CAST(300.00 AS Decimal(10, 2)), CAST(N'2026-01-11T18:45:47.430' AS DateTime))
INSERT [dbo].[Bagislar] ([BagisId], [BagisTipi], [Tutar], [Tarih]) VALUES (1014, N'Aylık', CAST(300.00 AS Decimal(10, 2)), CAST(N'2026-01-11T18:45:52.923' AS DateTime))
INSERT [dbo].[Bagislar] ([BagisId], [BagisTipi], [Tutar], [Tarih]) VALUES (2006, N'Tek Seferlik', CAST(123.00 AS Decimal(10, 2)), CAST(N'2026-01-15T09:48:37.623' AS DateTime))
INSERT [dbo].[Bagislar] ([BagisId], [BagisTipi], [Tutar], [Tarih]) VALUES (2007, N'Tek Seferlik', CAST(500.00 AS Decimal(10, 2)), CAST(N'2026-01-15T09:48:52.227' AS DateTime))
INSERT [dbo].[Bagislar] ([BagisId], [BagisTipi], [Tutar], [Tarih]) VALUES (2008, N'Aylık', CAST(1234567.00 AS Decimal(10, 2)), CAST(N'2026-01-15T09:49:08.080' AS DateTime))
INSERT [dbo].[Bagislar] ([BagisId], [BagisTipi], [Tutar], [Tarih]) VALUES (2009, N'Tek Seferlik', CAST(555.00 AS Decimal(10, 2)), CAST(N'2026-01-15T13:21:55.823' AS DateTime))
INSERT [dbo].[Bagislar] ([BagisId], [BagisTipi], [Tutar], [Tarih]) VALUES (2010, N'Tek Seferlik', CAST(500.00 AS Decimal(10, 2)), CAST(N'2026-01-15T13:24:35.267' AS DateTime))
INSERT [dbo].[Bagislar] ([BagisId], [BagisTipi], [Tutar], [Tarih]) VALUES (3009, N'Aylık', CAST(300.00 AS Decimal(10, 2)), CAST(N'2026-01-15T14:47:01.243' AS DateTime))
SET IDENTITY_INSERT [dbo].[Bagislar] OFF
GO
SET IDENTITY_INSERT [dbo].[Hayvanlar] ON 

INSERT [dbo].[Hayvanlar] ([Id], [Irk], [Yas], [Aciklama], [GorselYolu], [AsiDurumu], [Kisirlastirma], [SaglikDurumu], [Cinsiyet], [Kilo], [TurDurumu]) VALUES (3, N'BRITISH', 2, N'UYSAL', N'british.jpeg', N'TAM', 1, N'SAĞLIKLI', N'DİŞİ', CAST(4.00 AS Decimal(5, 2)), N'Kedi')
INSERT [dbo].[Hayvanlar] ([Id], [Irk], [Yas], [Aciklama], [GorselYolu], [AsiDurumu], [Kisirlastirma], [SaglikDurumu], [Cinsiyet], [Kilo], [TurDurumu]) VALUES (4, N'RETRIEVER', 3, N'SOSYAL', N'retriever.jpeg', N'TAM', 1, N'SAĞLIKLI', N'ERKEK', CAST(18.00 AS Decimal(5, 2)), N'Kopek')
INSERT [dbo].[Hayvanlar] ([Id], [Irk], [Yas], [Aciklama], [GorselYolu], [AsiDurumu], [Kisirlastirma], [SaglikDurumu], [Cinsiyet], [Kilo], [TurDurumu]) VALUES (5, N'BENGAL', 1, N'ENERJİK', N'bengal.jpeg', N'EKSİK', 0, N'KONTROL ALTINDA', N'ERKEK', CAST(3.00 AS Decimal(5, 2)), N'Kedi')
INSERT [dbo].[Hayvanlar] ([Id], [Irk], [Yas], [Aciklama], [GorselYolu], [AsiDurumu], [Kisirlastirma], [SaglikDurumu], [Cinsiyet], [Kilo], [TurDurumu]) VALUES (6, N'BULDOG', 4, N'SAKİN', N'buldog.jpeg', N'TAM', 1, N'SOLUNUM HASSASİYETİ', N'ERKEK', CAST(22.00 AS Decimal(5, 2)), N'Kopek')
INSERT [dbo].[Hayvanlar] ([Id], [Irk], [Yas], [Aciklama], [GorselYolu], [AsiDurumu], [Kisirlastirma], [SaglikDurumu], [Cinsiyet], [Kilo], [TurDurumu]) VALUES (7, N'SİBİRYAN', 2, N'DAYANIKLI', N'sibiryan.jpeg', N'TAM', 0, N'SAĞLIKLI', N'DİŞİ', CAST(5.00 AS Decimal(5, 2)), N'Kedi')
INSERT [dbo].[Hayvanlar] ([Id], [Irk], [Yas], [Aciklama], [GorselYolu], [AsiDurumu], [Kisirlastirma], [SaglikDurumu], [Cinsiyet], [Kilo], [TurDurumu]) VALUES (8, N'DOBERMAN', 1, N'ZEKİ', N'doberman.jpeg', N'EKSİK', 0, N'SAĞLIKLI', N'DİŞİ', CAST(32.00 AS Decimal(5, 2)), N'Kopek')
SET IDENTITY_INSERT [dbo].[Hayvanlar] OFF
GO
INSERT [dbo].[KayipIlanlari] ([HayvanAdi], [Turu], [Yas], [Renk], [Cinsiyet], [KaybolduguIl], [KayipTarihi], [IlanAciklamasi], [GorselYolu], [IlanOlusturmaTarihi], [Ilce]) VALUES (N'pati', N'Köpek', 2, N'siyah', N'Dişi', N'Adana', CAST(N'2026-01-01' AS Date), N'kayıp', N'siyah.jpg', CAST(N'2026-01-09T12:54:43.540' AS DateTime), N'seyhan')
INSERT [dbo].[KayipIlanlari] ([HayvanAdi], [Turu], [Yas], [Renk], [Cinsiyet], [KaybolduguIl], [KayipTarihi], [IlanAciklamasi], [GorselYolu], [IlanOlusturmaTarihi], [Ilce]) VALUES (N'boncuk', N'Kedi', 3, N'gri', N'Dişi', N'Balıkesir', CAST(N'2025-12-09' AS Date), N'isminr duyarlı bi kedi.', N'british.jpeg', CAST(N'2026-01-09T13:24:47.040' AS DateTime), N'erdek')
INSERT [dbo].[KayipIlanlari] ([HayvanAdi], [Turu], [Yas], [Renk], [Cinsiyet], [KaybolduguIl], [KayipTarihi], [IlanAciklamasi], [GorselYolu], [IlanOlusturmaTarihi], [Ilce]) VALUES (N'a', N'Kedi', 3, N'siyah', N'Dişi', N'Adıyaman', CAST(N'2026-01-15' AS Date), N'kayıp', N'kopek.jpg', CAST(N'2026-01-15T14:48:43.753' AS DateTime), N'asd')
GO
INSERT [dbo].[Kullanicilar] ([Ad], [Soyad], [TC], [Telefon], [Mail], [Adres], [DogumTarihi], [AylikGelir], [KullaniciAdi], [Sifre]) VALUES (N'Deneme', N'Kullanici', N'11111111111', N'05000000000', NULL, NULL, NULL, NULL, N'demo', N'1234')
GO
ALTER TABLE [dbo].[Bagislar] ADD  DEFAULT (getdate()) FOR [Tarih]
GO
ALTER TABLE [dbo].[KayipIlanlari] ADD  DEFAULT (getdate()) FOR [IlanOlusturmaTarihi]
GO
