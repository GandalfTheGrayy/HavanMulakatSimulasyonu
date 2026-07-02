# Havan Mülakat Simülasyonu (Pharmacy Exam & Interview Simulator)

[![.NET Framework](https://img.shields.io/badge/.NET%20Framework-v4.8-blue.svg)](https://dotnet.microsoft.com/download)
[![License](https://img.shields.io/badge/license-MIT-green.svg)](LICENSE)

C# Windows Forms kullanılarak geliştirilmiş, eczacılık alanındaki sınavlar ve iş mülakatları için tasarlanmış kapsamlı bir **mülakat simülasyon otomasyonudur**. Uygulama; CSV/dosya tabanlı soru havuzu yönetim sistemi, dinamik oturum geçmişi loglayıcısı ve sınav istatistik raporlayıcısı modüllerini içermektedir.

A desktop-based **Pharmacy Exam and Interview Simulator** built with **C# Windows Forms**. Designed to assist in evaluating pharmacy candidates, the application coordinates text-file/CSV question directories, registers dynamic session states, manages test CRUD workflows, and produces structured analytical success logs.

---

## 📋 İçindekiler / Table of Contents
- [Özellikler / Features](#-ozellikler--features)
- [Kullanılan Teknolojiler / Tech Stack](#-kullanilan-teknolojiler--tech-stack)
- [Proje Yapısı / Directory Structure](#-proje-yapisi--directory-structure)
- [Kurulum ve Çalıştırma / Getting Started](#-kurulum-ve-calistirma--getting-started)

---

## 🌟 Özellikler / Features

### 🇹🇷 Türkçe
* **Soru Yönetimi (CRUD):** Mülakat sorularını ekleme, güncelleme, silme ve listeleme arayüzü (`QuestionManagerForm`).
* **Dosya Tabanlı Veri Entegrasyonu (`FileService`):** Soru havuzunu ve kullanıcı oturumlarını yerel CSV/Text dosyalarından yükleme ve kaydetme mimarisi.
* **Oturum Yönetimi (`SessionState`):** Sınav süresince kullanıcının verdiği cevapları, doğruları/yanlışları ve anlık sınav durumunu hafızada güvenle izleme.
* **Detaylı Raporlama (`ReportService`):** Sınav sonuçlarını, başarı oranlarını ve puan istatistiklerini raporlayarak analiz çıktıları üretme.
* **Süre & Puanlama Simülatörü:** Adayların hız ve doğruluk oranlarını ölçen zamanlanmış test motoru.

### 🇬🇧 English
* **Question Roster CRUD:** Complete panel to add, edit, delete, and list test categories and scenarios (`QuestionManagerForm`).
* **Local File Integration (`FileService`):** Parses questions databases and logs student sessions utilizing structured local CSV files.
* **Active Session Registry (`SessionState`):** Securely tracks current candidate responses, correct/incorrect selections, and active scoring states.
* **Analytical Report Engine (`ReportService`):** Outputs candidate performance graphs, correct/incorrect metrics, and final scoring parameters.
* **Countdown Schedulers:** Configurable timers to evaluate candidates' speed and decision-making accuracy under pressure.

---

## 🛠️ Kullanılan Teknolojiler / Tech Stack

* **Language/UI:** C# (.NET Framework v4.8) Windows Forms
* **File System Parsers:** Structured CSV / File Stream Readers
* **Reporting Output:** Formatted CSV reports engine

---

## 🏗️ Proje Yapısı / Directory Structure

```
eczane mülakat/
├── .gitignore                  # Visual Studio standard ignores (bin, obj, .vs)
├── README.md                   # Premium bilingual documentation
├── oturum.csv                  # Cached user session outputs
├── sorular.txt                 # Pharmacy question bank dataset
│
└── eczane_mulakat/             # C# Solution Folder
    ├── eczane_mulakat.sln
    └── eczane_mulakat/
        ├── Form1.cs            # Main Interview/Test simulator UI
        ├── QuestionManagerForm.cs # Admin panel managing questions registry (CRUD)
        │
        ├── Question.cs         # Data entity representing questions
        ├── SessionState.cs     # Mapped registry tracking active scores
        │
        ├── FileService.cs      # Core IO service parsing CSV datasets
        └── ReportService.cs    # Exporter compiling scores statistics reports
```

---

## 🚀 Kurulum ve Çalıştırma / Getting Started

### Prerequisites / Gereksinimler
* Visual Studio (with C# desktop development workloads installed)
* .NET Framework v4.8 runtime

### Adım 1: Çalıştırma / Build and Run
1. Visual Studio'da `eczane_mulakat/eczane_mulakat.sln` dosyasını açın.
2. Projeyi derleyin (Build) ve **Start (F5)** butonuna basarak uygulamayı çalıştırın.
3. Yönetici paneline erişip soru bankasını düzenlemek için **Soru Yönetimi** butonunu kullanabilirsiniz.

---
Developed by **[GandalfTheGrayy](https://github.com/GandalfTheGrayy)**. Licensed under MIT.
