# Kos Mbak Merry (Versi Lite)

Aplikasi web untuk mengelola kos: data kamar, penghuni, dan pembayaran bulanan.
Dibuat untuk mata kuliah **Pemrograman Framework .NET** (Universitas Advent Indonesia).

| Nama | NIM |
|---|---|
| Chris Maruli Siagian | 2481004 |
| Nico Fajar Raja Nainggolan | 2481023 |

## Teknologi

- ASP.NET Core MVC (.NET 10) dan REST API
- Entity Framework Core 9 + Pomelo MySQL
- MySQL 8.0
- Bootstrap 5

## Fitur

- **Beranda**: tabel Kamar (nomor, harga, status, penghuni) dan tabel Penghuni aktif.
- **Kamar**: tambah, ubah harga, hapus. Kamar yang masih berpenghuni atau punya riwayat penghuni tidak bisa dihapus.
- **Penghuni**: tambah, ubah (nama, no HP, tanggal masuk), dan **Keluar** (data tidak dihapus, kamar menjadi Kosong).
- **Pembayaran**: catat pembayaran per bulan, lihat status per bulan (Lunas / Cicilan / Belum bayar), hapus pembayaran. Status dihitung otomatis dari total pembayaran bulan itu.
- **Login admin** (cookie) untuk semua halaman MVC.

## Cara menjalankan

### 1. Prasyarat
- .NET 10 SDK
- Visual Studio 2026 (atau `dotnet` CLI)
- MySQL 8.0 dan MySQL Workbench

### 2. Siapkan database
Jalankan di MySQL Workbench sebagai root (ganti `<password>`):

```sql
CREATE DATABASE IF NOT EXISTS kos_mbak_merry_db;
CREATE USER IF NOT EXISTS 'kosapp'@'localhost' IDENTIFIED BY '<password>';
GRANT ALL PRIVILEGES ON kos_mbak_merry_db.* TO 'kosapp'@'localhost';
FLUSH PRIVILEGES;
```

### 3. Isi user-secrets
Jalankan di folder yang berisi `KosMbakMerry.csproj` (ganti `<port>`, `<password>`, dan `<password-admin>`):

```
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=127.0.0.1;Port=<port>;Database=kos_mbak_merry_db;User=kosapp;Password=<password>"
dotnet user-secrets set "Admin:Username" "admin"
dotnet user-secrets set "Admin:Password" "<password-admin>"
```

User-secrets hanya tersimpan di komputer masing-masing dan tidak ikut ke GitHub.

### 4. Buat tabel
```
dotnet tool install --global dotnet-ef --version 9.*
dotnet ef database update
```

### 5. Jalankan
Buka `KosMbakMerry.csproj` lewat **File → Open → Project/Solution**, pilih profil **http**, lalu F5.
Atau lewat terminal:

```
dotnet run --launch-profile http
```

Buka `http://localhost:5012`, lalu login dengan akun admin dari langkah 3.
Pada environment Development, data contoh (8 kamar dan 6 penghuni) diisi otomatis kalau tabel masih kosong.

## REST API

| Alamat | Keterangan |
|---|---|
| `/api/kamar` | Kamar: GET, GET `{id}`, POST, PUT, DELETE |
| `/api/penghuni` | Penghuni aktif: GET, GET `{id}`, POST, PUT, DELETE (DELETE = Keluar, data dan riwayat tetap tersimpan) |

## Batasan versi lite

- REST API **tidak** dilindungi login (hanya halaman MVC yang dilindungi).
- Hanya satu akun admin, dengan username dan password dari user-secrets.
- Tidak ada pencarian dan filter, halaman detail, maupun laporan tunggakan.