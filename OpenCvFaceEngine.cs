using System;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;

namespace FaceDetectionOOP;

public interface IFaceRecognitionEngine
{
    Task StartRealTimeDetectionAsync();
}

public class OpenCvFaceEngine : IFaceRecognitionEngine
{
    private readonly string _cascadePath;
    private readonly string _bridgeScriptPath = "cv_engine_bridge.py";

    public OpenCvFaceEngine(string cascadePath = "haarcascade_frontalface_default.xml")
    {
        _cascadePath = cascadePath;
        EnsureBridgeScript();
    }

    private void EnsureBridgeScript()
    {
        string script = @"
import cv2
import sys
import time

cascade_path = sys.argv[1]
face_cascade = cv2.CascadeClassifier(cascade_path)

cap = None
for idx in [0, 1]:
    temp_cap = cv2.VideoCapture(idx, cv2.CAP_AVFOUNDATION)
    time.sleep(0.5)
    if temp_cap.isOpened():
        ret, frame = temp_cap.read()
        if ret and frame is not None:
            cap = temp_cap
            break
    temp_cap.release()

if cap is None:
    print('ERR:Kamera acilamadi. Sistem Ayarlari > Gizlilik ve Guvenlik > Kamera bolumunden Terminal iznini kontrol edin.', flush=True)
    sys.exit(1)

print('READY:Kamera ve OpenCV motoru baslatildi', flush=True)
last_count = -1

while True:
    ret, frame = cap.read()
    if not ret:
        continue

    frame = cv2.flip(frame, 1)
    gray = cv2.cvtColor(frame, cv2.COLOR_BGR2GRAY)
    gray = cv2.equalizeHist(gray)

    faces = face_cascade.detectMultiScale(gray, scaleFactor=1.1, minNeighbors=5, minSize=(60, 60))
    count = len(faces)

    if count != last_count:
        print(f'COUNT:{count}', flush=True)
        last_count = count

    cv2.rectangle(frame, (0, 0), (frame.shape[1], 45), (25, 25, 30), -1)
    cv2.putText(frame, f'OpenCV Yuz Tanima (C# OOP) | Yuz: {count} | Cikis: Q veya ESC',
                (15, 30), cv2.FONT_HERSHEY_SIMPLEX, 0.65, (0, 255, 180), 2)

    for i, (x, y, w, h) in enumerate(faces, 1):
        cv2.rectangle(frame, (x, y), (x + w, y + h), (0, 255, 0), 2)
        cv2.rectangle(frame, (x, y - 28), (x + 95, y), (0, 255, 0), -1)
        cv2.putText(frame, f'Yuz #{i}', (x + 8, y - 8), cv2.FONT_HERSHEY_SIMPLEX, 0.6, (0, 0, 0), 2)

    cv2.imshow('OpenCV Yuz Tanima - OOP Odevi', frame)
    key = cv2.waitKey(1) & 0xFF
    if key == 27 or key == ord('q') or key == ord('Q'):
        break

cap.release()
cv2.destroyAllWindows()
";
        File.WriteAllText(_bridgeScriptPath, script.Trim());
    }

    public async Task StartRealTimeDetectionAsync()
    {
        var psi = new ProcessStartInfo
        {
            FileName = ".venv/bin/python3",
            ArgumentList = { _bridgeScriptPath, _cascadePath },
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = false
        };

        using var process = Process.Start(psi);
        if (process == null)
        {
            Console.WriteLine("[HATA] OpenCV motoru baslatilamadi.");
            return;
        }

        string? line;
        while ((line = await process.StandardOutput.ReadLineAsync()) != null)
        {
            if (line.StartsWith("COUNT:"))
            {
                int count = int.Parse(line.Substring(6));
                var result = new FaceDetectionResult(count, count > 0 ? "Yuz Tespit Edildi" : "Araniyor...");
                Console.ForegroundColor = count > 0 ? ConsoleColor.Green : ConsoleColor.Yellow;
                Console.WriteLine(result.ToString());
                Console.ResetColor();
            }
            else if (line.StartsWith("READY:"))
            {
                Console.WriteLine($"[BILGI] {line.Substring(6)}");
            }
            else if (line.StartsWith("ERR:"))
            {
                Console.WriteLine($"[HATA] {line.Substring(4)}");
            }
        }

        await process.WaitForExitAsync();
    }
}
