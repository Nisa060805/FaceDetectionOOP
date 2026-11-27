using System;

namespace FaceDetectionOOP;

public class FaceDetectionResult
{
    public DateTime Timestamp { get; }
    public int DetectedCount { get; }
    public string Status { get; }

    public FaceDetectionResult(int detectedCount, string status)
    {
        Timestamp = DateTime.Now;
        DetectedCount = detectedCount;
        Status = status;
    }

    public override string ToString()
    {
        return $"[{Timestamp:HH:mm:ss}] Tespit Edilen Yuz Sayisi: {DetectedCount} | Durum: {Status}";
    }
}
