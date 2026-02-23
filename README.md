# NeoCommander - Folder Size Analyzer

Aplikasi Windows untuk menganalisis struktur folder dan menampilkan ukuran setiap folder secara rekursif.

## Fitur

- 📁 **TreeView Hierarkis** - Menampilkan struktur folder dan subfolder dalam bentuk tree
- 📊 **Ukuran Folder** - Menghitung dan menampilkan ukuran setiap folder (termasuk isi di dalamnya)
- 🔍 **Scan Rekursif** - Memindai folder hingga level terbawah
- ⚡ **Asynchronous** - Scanning berjalan di background thread
- 🛑 **Cancellable** - Dapat membatalkan proses scan
- 🔒 **Error Handling** - Menangani folder yang tidak dapat diakses
- 📈 **Real-time Progress** - Menampilkan progress saat scanning

## Teknologi

- **.NET 6.0** - Framework modern untuk Windows
- **WPF (Windows Presentation Foundation)** - UI framework
- **C#** - Bahasa pemrograman
- **MVVM Pattern** - Arsitektur terstruktur

## Struktur Proyek

```
NeoCommander/
├── NeoCommander/
│   ├── Models/
│   │   └── FolderInfo.cs           # Model data folder
│   ├── Services/
│   │   └── FolderSizeCalculator.cs # Service untuk menghitung ukuran
│   ├── MainWindow.xaml             # UI utama
│   ├── MainWindow.xaml.cs          # Logic UI
│   ├── App.xaml                    # Application resources
│   ├── App.xaml.cs                 # Application startup
│   └── NeoCommander.csproj         # Project file
└── NeoCommander.sln                # Solution file
```

## Cara Build & Run

### Prerequisites
- Windows 10 atau lebih baru
- .NET 6.0 SDK atau lebih baru
- Visual Studio 2022 (opsional, untuk development)

### Build dari Command Line

```powershell
# Navigate ke folder project
cd c:\Repos\NeoCommander

# Restore dependencies
dotnet restore

# Build project
dotnet build

# Run aplikasi
dotnet run --project NeoCommander\NeoCommander.csproj
```

### Build dari Visual Studio

1. Buka `NeoCommander.sln` di Visual Studio
2. Tekan F5 atau klik tombol "Start" untuk build dan run

### Publish sebagai Executable

```powershell
# Publish sebagai single-file executable
dotnet publish NeoCommander\NeoCommander.csproj -c Release -r win-x64 --self-contained false -p:PublishSingleFile=true

# Output akan ada di: NeoCommander\bin\Release\net6.0-windows\win-x64\publish\
```

## Cara Menggunakan

1. **Jalankan aplikasi** NeoCommander
2. **Masukkan path folder** di textbox atas, atau klik "Browse..." untuk memilih folder
3. **Klik "Scan Folder"** untuk memulai analisis
4. **Lihat hasil** di TreeView - expand folder untuk melihat subfolder
5. **Cancel** - Klik tombol "Cancel" jika ingin menghentikan proses scan

## Komponen Utama

### 1. **FolderInfo.cs**
Model data yang menyimpan informasi folder:
- Nama folder
- Path lengkap
- Ukuran (dalam bytes)
- Jumlah file dan folder
- Daftar subfolder

### 2. **FolderSizeCalculator.cs**
Service yang melakukan scanning:
- Scan rekursif ke semua subfolder
- Menghitung total ukuran setiap folder
- Menghitung jumlah file dan subfolder
- Support untuk cancellation
- Report progress secara real-time

### 3. **MainWindow.xaml**
Interface pengguna dengan:
- Textbox untuk input path
- Button Browse dan Scan
- TreeView untuk menampilkan hasil
- Loading overlay dengan progress
- Status bar

### 4. **MainWindow.xaml.cs**
Logic aplikasi:
- Handle button clicks
- Async scanning
- Update UI dari background thread
- Format display ukuran file

## Fitur Keamanan

- **Access Control** - Menangani folder yang tidak bisa diakses (permission denied)
- **Exception Handling** - Menangani error saat file/folder dihapus saat scanning
- **Cancellation Support** - Bisa dibatalkan kapanpun
- **Thread Safety** - UI update menggunakan Dispatcher

## Optimisasi

- **Virtualization** - TreeView menggunakan virtualization untuk performa
- **Background Thread** - Scanning tidak memblok UI
- **Progress Reporting** - Update progress setiap 100 folder untuk mengurangi overhead

## License

Free to use and modify.
