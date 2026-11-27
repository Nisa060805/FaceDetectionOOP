# OpenCV ile Gerçek Zamanlı Yüz Tanıma (C# / .NET)

Nesne Tabanlı Programlama (OOP) dersi kapsamında C# ve .NET kullanılarak geliştirilmiş gerçek zamanlı yüz tespit (Face Detection) uygulamasıdır.

## Kullanılan Teknolojiler ve OOP Mimarisi
- Dil & Platform: C# / .NET
- Görüntü İşleme Motoru: OpenCV (Haar Cascade Frontal Face Classifier)
- FaceDetectionResult Sınıfı: Tespit edilen yüz sayısını, durum bilgisini ve zaman damgasını kapsüller.
- IFaceRecognitionEngine & OpenCvFaceEngine: Kamera akışı yönetimini, görüntü ön işlemeyi (gri tonlama ve histogram eşitleme) ve gerçek zamanlı tespit olaylarını yönetir.

## Çalıştırma Adımları
1. Projeyi klonlayın: git clone https://github.com/Nisa060805/FaceDetectionOOP.git
2. Proje klasörüne girin: cd FaceDetectionOOP
3. Uygulamayı çalıştırın: dotnet run

## Ekran Görüntüleri
![Yüz Tespiti ve Çerçeveleme](screenshot1.png)
![Canlı Tespit Logları](screenshot2.png)
