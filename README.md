
# 📸 Memories of Sawahlunto

> *"Sebuah perjalanan menyusuri jejak kenangan di Kota Kuali demi mencari satu alasan untuk pulang."*

[![Play on Itch.io](https://img.shields.io/badge/Play_on-Itch.io-FA5C5C?style=for-the-badge&logo=itch.io&logoColor=white)](https://porispop.itch.io/memories-of-sawahlunto)
[![Engine](https://img.shields.io/badge/Engine-Unity_2D-000000?style=for-the-badge&logo=unity&logoColor=white)](https://unity.com/)
[![Platform](https://img.shields.io/badge/Platform-WebGL_(HTML5)-blue?style=for-the-badge)]()
[![Genre](https://img.shields.io/badge/Genre-Narrative_%7C_Puzzle_%7C_Adventure-8B5A2B?style=for-the-badge)]()

**Memories of Sawahlunto** adalah game naratif *2D side-scrolling puzzle-adventure* berbalut gaya visual *retro pixel art* yang dikembangkan untuk memperkenalkan sejarah, kebudayaan, dan kuliner khas Kota Sawahlunto, Sumatra Barat. Proyek ini dikembangkan menggunakan metode *Project Based Learning* (PBL) dengan siklus *Game Development Life Cycle* (GDLC) oleh **Kelompok Game Wisata — TMD 5B, Politeknik Negeri Jakarta**.

## ✨ Fitur Utama

* **4 Destinasi Ikonik & Variasi Mekanik:**
  1. **Map 1 — Pasar Sawahlunto:** Eksplorasi suasana pasar pagi, *platforming* ringan melewati kerbau, serta interaksi kuliner lokal (*kue pinyaram*) bersama **Mak Uni** dan **Buyung**.
  2. **Map 2 — Kota Tua (Museum Goedang Ransoem & Stasiun Kereta Api):** Teka-teki *Hidden Object* dan penataan *Drag & Drop* vitrin artefak sejarah (dapur umum 3.900 kg beras/hari & lokomotif uap legendaris **E1060 "Mak Itam"**) bersama **Pak Fikri** dan **Uda Pras**.
  3. **Map 3 — Danau Biru:** *Precision platforming* menelusuri jalur bekas tambang terbuka di tengah hujan, menghindari kejatuhan tinggi, dan melompati ombak genangan air.
  4. **Map 4 — Puncak Cemara:** Mekanik *Stealth* sederhana (bersembunyi di balik semak) melewati penjagaan **Pak Andi** untuk memotret matahari terbenam di balik **Bukit Polan** serta mencicipi **sup Silungkang** buatan **Uni Marni**.
* **Sistem Kamera & Jurnal Memori:** Mengabadikan 5 foto memori utama di *Photo Spot* setiap area, mencatat refleksi otomatis ke dalam jurnal, dan memperbarui galeri dinding di rumah Pak Itam (*Hub*).
* **Visual & Audio Lokal:** Gaya *pixel art* dengan palet warna *earthy tone* (resolusi referensi $320 \times 180$ piksel, PPU 64) yang dipadukan dengan musik latar melodi sentimental *dreamy pop*.
* **Penyimpanan Otomatis (*Auto-Save*):** Progres permainan, foto, dan catatan jurnal tersimpan otomatis menggunakan format JSON ke `IndexedDB` (WebGL).

---

## 🎮 Kontrol Permainan

| Input / Tombol | Fungsi / Aksi |
| :--- | :--- |
| `A` `D` / `←` `→` | Bergerak & navigasi karakter |
| `Spasi` / `↑` | Melompat (*Platforming*) & melanjutkan dialog / *cutscene* |
| `E` | Berinteraksi dengan NPC / objek & mengambil foto di *Photo Spot* |
| `Klik Kiri Mouse` | Berinteraksi dengan puzzle |
| `E` | Berinteraksi dengan NPC / objek & mengambil foto di *Photo Spot* |
| `C` / `S` / `↓` | Jongkok / bersembunyi di balik semak (*Stealth Mode*) |
| `Esc` | Membuka menu *Pause* & pengaturan audio/tampilan |
| `M` | Membuka peta Sawahlunto |

---

## 🛠️ Teknologi & Arsitektur Proyek

* **Game Engine:** Unity 2D Ver. 6.3 LTS (Target Build: WebGL / HTML5)
* **Resolusi & Kamera:** Rasio aspek `16:9` (1920x1080 display), kalibrasi *Pixel Perfect Camera* (PPU 64, kanvas UI $320 \times 180$ piksel, *9-Slice UI*).
* **Sistem Data & Dialog:** Mesin dialog berbasis JSON dengan dukungan *subtitle* ganda (Bahasa Inggris (untuk ke depannya) & Bahasa Indonesia) serta manajemen *mini-cutscene*.
* **Desain UI/UX & Aset Visual:** Figma (11 *wireframe* layar), Aseprite / Pixel Editor (sprite 24 FPS, *tilemap* modular 128 px), tipografi *Jersey 20*, *Geist Pixel*, dan *Handjet*.
* **Audio Engineering:** BandLab (komposisi BGM  & *sentimental instrumental*) serta penyuntingan SFX/Ambience berlisensi terbuka.

---

## 📂 Struktur Direktori Aset (Unity)

```text
Assets/
├── Audio/
│   ├── BGM/              # Musik latar Etnik Talempong & Sentimental Dream Pop
│   └── SFX/              # Efek suara interaksi (kamera, peluit kereta) & lingkungan
├── Scripts/              # Modular C# scripts (Movement, Dialogue JSON, Puzzle, Save/Load)
├── Sprites/
│   ├── Characters/       # Sprite & animasi karakter utama (Rian)
│   ├── NPC/              # Sprite & potret dialog (Pak Itam, Mak Uni, Pak Fikri, dll.)
│   ├── Environment/      # Tilemap & background 4 area wisata Sawahlunto
│   └── Items/            # Properti artefak museum, stasiun, kerikil, dan kamera
├── UI/                   # Prefab & aset antarmuka (HUD, Dialog, Puzzle Overlay, Jurnal)
└── Scenes/               # 9 Scene utama (Main Menu, Intro, Hub Rumah Pak Itam, Map 1–4, Ending)
```

---

## 🚀 Cara Menjalankan Proyek

### Memainkan Langsung di Browser
Kunjungi halaman resmi game di Itch.io dan klik **Run Game**:
👉 **[https://porispop.itch.io/memories-of-sawahlunto](https://porispop.itch.io/memories-of-sawahlunto)**

### Membuka Proyek di Unity Editor (Development)
1. *Clone* repositori ini ke komputer lokal Anda:
   ```bash
   git clone https://github.com/username/memories-of-sawahlunto.git
   ```
2. Buka **Unity Hub**, klik **Add > Add project from disk**, lalu arahkan ke folder proyek.
3. Gunakan versi Unity 2D yang sesuai dengan konfigurasi proyek, buka *scene* utama di `Assets/Scenes/MainMenu.unity`, dan tekan tombol **Play**.

---

## 🎖️ Kredit Aset & Atribusi Lisensi

Proyek ini menggunakan aset pendukung eksternal berlisensi terbuka (*CC0*, *CC BY*, dan *SIL Open Font License*). Rincian teks lisensi lengkap dapat dilihat pada berkas [`LICENSES.txt`](LICENSES.txt).

| Kategori | Nama Aset / Komponen | Pembuat / Sumber | Lisensi | Keterangan Penggunaan |
| :--- | :--- | :--- | :--- | :--- |
| **Konsep Visual** | Konsep Awal Karakter **Pak Itam** | **Ade Rahma Yuly, S.Kom., M.Ds.** (PIC / Mitra Proyek Kota Sawahlunto) | All Rights Reserved  | Acuan desain wajah dan gaya visual karakter utama/NPC. |
| **Audio (BGM)** | Musik Latar Prolog & Epilog (*Half Mist*) | **Half Mist** | All Rights Reserved  | Musik instrumental latar untuk adegan *Cutscene* Intro dan Ending. |
| **Audio (BGM)** | Musik Latar Utama (Sentimental Dreamy Pop) | **Felix Tinus Husada Siahaan (Sada)** (via BandLab) | Hak Cipta Tim / All Rights Reserved | Komposisi orisinal untuk eksplorasi Map 1–4 dan Hub Rumah Pak Itam. |
| **Audio (SFX & Ambience)** | Efek Suara Interaksi & Lingkungan (Kamera, Peluit Kereta, Kerbau, Hujan/Angin, Semak, Langkah Kaki) | Kontributor Komunitas **Freesound.org** & **Opengameart.org** (Atribusi lengkap dalam licenses.txt) | CC0 1.0 / CC BY 4.0 | Digunakan untuk umpan balik interaksi dan suasana alami tiap destinasi. |
| **Tipografi (Font)** | **Jersey 20** | **Sarah Cadigan-Fried** (Google Fonts) | SIL Open Font License 1.1 | Teks judul menu utama dan elemen antarmuka utama. |
| **Tipografi (Font)** | **Geist Pixel** | **Andrés Briganti / Evil Rabbit / Guillermo Rauch** (Google Fonts) | SIL Open Font License 1.1 | Teks kotak dialog karakter dan terjemahan Bahasa Tansi. |
| **Tipografi (Font)** | **Handjet** | **David Březina / Rosetta** (Google Fonts) | SIL Open Font License 1.1 | Teks catatan refleksi Rian di dalam buku jurnal. |
| **Tipografi (Font)** | **Jacquard 24** | **Sarah Cadigan-Fried** (Google Fonts) | SIL Open Font License 1.1 | Elemen tipografi dekoratif pada logo judul permainan. |

---

<p align="center">
  Dibuat dengan ❤️ untuk memperkenalkan keindahan sejarah dan budaya <b>Kota Sawahlunto</b>.
</p>
