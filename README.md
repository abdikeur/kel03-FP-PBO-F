# Fractional Calculation

> Baca `SOAL.md` dulu. Proposal dan Laporan Akhir dikumpulkan di Classroom (bukan di repo). Ganti semua `TULIS_DI_SINI` di berkas ini dan berkas catatan lain. Berkas yang masih memuat
> `TULIS_DI_SINI` dianggap belum diisi.

## Tautan

- Paket rilis (GitHub Releases, zip yang dapat langsung dijalankan): `https://drive.google.com/drive/folders/1YDzFteGn4iFLCn7nzqK84Z4yryfH6OIi?usp=sharing`

## Kelompok

| Nama | NRP | Akun GitHub |
|---|---|---|
| 5025251077 | Bastian Gerry Simangunsong | tianucong |
| 5025251088 | I Komang Bagus Alvero Wisnawa| M4RUT1 |
| 5025251099 | Faris Rashid Azizi | abdikeur |

## Ide dan pembeda

- Ide dalam satu kalimat: Visualisasi batang untuk menggambarkan penjumlahan dan pengurangan pecahan serta penyederhanaan pecahan
- Apa yang membuatnya berbeda dari aplikasi serupa lain: Menggunakan batang untuk visualisasi pecahan sehingga mudah dimengerti anak SD

## Untuk guru

- Mata pelajaran dan jenjang: Matematika Kelas 5
- Tujuan belajar: Membantu anak kelas 4-6 SD belajar cara menjumlah, mengurangi, dan menyederhanakan pecahan menjadi lebih kecil dengan visualisasi berbentuk batang untuk mempermudah pemahaman
- Cakupan materi (dan sumber rujukannya): Penjumlahan, pengurangan, dan penyederhanaan pecahan
- Cara menjalankan dan memakai: Download `FractionalCalculation_Release.zip` lalu extract zip dan jalankan `Aplikasi.exe`

## Rancangan

Jelaskan singkat arsitektur aplikasi dan pola desain yang dipakai (mis. Strategy untuk penilaian). Tempel diagram kelas (Mermaid)
yang cocok dengan kode.



```mermaid
classDiagram
direction TB

class ManajerSesi {
    -ISumberSoal _sumber
    -IPenilaiLangkah _penilai
    -IPenyimpanan _penyimpanan
    -PerekamRiwayatLatihan? _perekam
    +SoalPecahan SoalAktif
    +BatangPecahan? BatangA
    +BatangPecahan? BatangB
    +BatangPecahan? BatangHasil
    +int Skor
    +int Langkah
    +bool SoalSudahBenar
    +event SkorBerubah
    +event LevelSelesai
    +event UmpanBalikDiberikan
    +ManajerSesi(ISumberSoal sumber, IPenilaiLangkah penilai, IPenyimpanan penyimpanan, PerekamRiwayatLatihan? perekam)
    +MulaiLevel(int nomor) void
    +IrisBatang(PilihanBatang pilihan, int faktor) void
    +GabungBatang(PilihanBatang pilihan, int pembagi) void
    +ResetSoal() void
    +JawabSoal() HasilEvaluasi
    +SoalBerikutnya() void
}

class LevelBelajar {
    +int Nomor
    +string Nama
    +IReadOnlyList~SoalPecahan~ DaftarSoal
    +int JumlahSoal
    +int SkorMaksimal
}

class SoalPecahan {
    <<abstract>>
    +string Id
    +int Level
    +string Petunjuk
    +int LangkahMinimal
    +BatangPecahan BatangA
    +BatangPecahan? BatangB
    #SoalPecahan(string id, int level, string petunjuk, BatangPecahan batangA, BatangPecahan? batangB, int langkahMinimal)
    +Evaluasi(BatangPecahan batangA, BatangPecahan? batangB)* HasilEvaluasi
    +ToString() string
}

class SoalPenyederhanaan {
    +Evaluasi(BatangPecahan batangA, BatangPecahan? batangB) HasilEvaluasi
}

class SoalPenjumlahan {
    +Evaluasi(BatangPecahan batangA, BatangPecahan? batangB) HasilEvaluasi
}

class SoalPengurangan {
    +Evaluasi(BatangPecahan batangA, BatangPecahan? batangB) HasilEvaluasi
}

class BatangPecahan {
    +int Pembilang
    +int Penyebut
    +BatangPecahan(int pembilang, int penyebut)
    +Iris(int faktor) void
    +Gabung(int pembagi) void
    +Sederhanakan() BatangPecahan
    +SamaNilaiDengan(BatangPecahan lain) bool
    +ToString() string
}

class HasilEvaluasi {
    +bool Benar
    +string PesanUmpanBalik
    +BatangPecahan? JawabanBenar
}

class ISumberSoal {
    <<interface>>
    +Muat() IReadOnlyList~LevelBelajar~
}

class IPenilaiLangkah {
    <<interface>>
    +Nilai(int langkahDipakai, int langkahMinimal) int
}

class IPenyimpanan {
    <<interface>>
    +Muat(string kunci) string?
    +Simpan(string kunci, string nilai) void
}

class IPenyimpananProgres {
    <<interface>>
    +Simpan(ProgresPemain progres) void
    +Muat() ProgresPemain
}

class IDisposable {
    <<interface>>
}

class SumberSoalBawaan
class PenilaiBebas
class PenilaiLangkahMinimal
class PenyimpananBerkas
class PenyimpananBerprefiks
class PenyimpananJson
class PenyimpananMemori

class ProgresPemain {
    +IReadOnlyDictionary~int,int~ BintangPerLevel
    +int SkorTertinggi
    +CatatHasil(int level, int bintang, int skor) void
}

class PerekamRiwayatLatihan {
    -TextWriter _tulis
    +Catat(string baris) void
    +Dispose() void
}

class Exception
class PotonganBelumSamaException
class PecahanTidakValidException
class PenyederhanaanTidakMungkinException

SoalPenyederhanaan --|> SoalPecahan : is-a
SoalPenjumlahan --|> SoalPecahan : is-a
SoalPengurangan --|> SoalPecahan : is-a

PotonganBelumSamaException --|> Exception : is-a
PecahanTidakValidException --|> Exception : is-a
PenyederhanaanTidakMungkinException --|> Exception : is-a

SumberSoalBawaan ..|> ISumberSoal : is-a
PenilaiBebas ..|> IPenilaiLangkah : is-a
PenilaiLangkahMinimal ..|> IPenilaiLangkah : is-a
PenyimpananBerkas ..|> IPenyimpanan : is-a
PenyimpananBerprefiks ..|> IPenyimpanan : is-a
PenyimpananJson ..|> IPenyimpananProgres : is-a
PenyimpananMemori ..|> IPenyimpananProgres : is-a
PerekamRiwayatLatihan ..|> IDisposable : is-a

LevelBelajar "1" *-- "1..*" SoalPecahan : has-a
SoalPecahan "1" *-- "1..2" BatangPecahan : has-a
ManajerSesi "1" *-- "0..2" BatangPecahan : has-a

ManajerSesi "1" o-- "0..1" LevelBelajar : has-a
ManajerSesi "1" o-- "1" ISumberSoal : has-a
ManajerSesi "1" o-- "1" IPenilaiLangkah : has-a
ManajerSesi "1" o-- "1" IPenyimpanan : has-a
ManajerSesi "1" o-- "0..1" PerekamRiwayatLatihan : has-a
PenyimpananBerprefiks "1" o-- "1" IPenyimpanan : has-a

SoalPecahan ..> HasilEvaluasi : returns
ManajerSesi ..> HasilEvaluasi : receives
IPenyimpananProgres ..> ProgresPemain : saves/loads

SoalPenjumlahan ..> PotonganBelumSamaException : throws
SoalPengurangan ..> PotonganBelumSamaException : throws
SoalPengurangan ..> PecahanTidakValidException : throws
BatangPecahan ..> PecahanTidakValidException : throws
```



## Cara menjalankan (untuk pengembang)

```bash
dotnet run --project src/Aplikasi/Aplikasi.csproj
```

## Membuat paket rilis

```bash
dotnet publish src/Aplikasi/Aplikasi.csproj -c Release -r win-x64 --self-contained false -o ./release
Remove-Item ./release/*.pdb
Compress-Archive -Path ./release/* -DestinationPath ./FractionalCalculation-Release.zip -Force
```


## Status persyaratan

Isi dengan `selesai`, `sebagian`, atau `belum`.

| ID | Persyaratan | Status | Catatan |
|---|---|---|---|
| P1-P7 | Produk (ide, pedagogi, dapat dijalankan, progres, etika, uji coba, panduan) | Selesai | Aplikasi berjalan, progres disimpan ke `progres.json` melalui PenyimpananBerkas|
| K1-K5 | Enkapsulasi, komposisi/pewarisan, polimorfisme, abstract/interface/DI, exception/life cycle | Selesai | SoalPenjumlahan mewarisi abstract class SoalPecahan (override Evaluasi), IPenilaiLangkah disuntik ke ManajerSesi |
| K6 | Event | Selesai | ManajerSesi memicu event SkorBerubah yang dilanggani oleh FormBelajar untuk memperbarui skor otomatis |
| K7 | Logika murni | Selesai | Logika berdiri sendiri tanpa ketergantungan pada `System.Windows.Forms` |

## Yang belum selesai

Tidak ada