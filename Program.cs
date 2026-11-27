using System;
using System.Threading.Tasks;

namespace FaceDetectionOOP;

class Program
{
    static async Task Main()
    {
        Console.WriteLine("===============================================");
        Console.WriteLine("   OPENCV GERCEK ZAMANLI YUZ TANIMA (C# OOP)");
        Console.WriteLine("===============================================");

        IFaceRecognitionEngine engine = new OpenCvFaceEngine("haarcascade_frontalface_default.xml");
        await engine.StartRealTimeDetectionAsync();

        Console.WriteLine("[BILGI] Uygulama sonlandirildi.");
    }
}
