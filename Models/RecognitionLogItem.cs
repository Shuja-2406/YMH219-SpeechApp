namespace YMH219_SpeechApp.Models;

public class RecognitionLogItem
{
    public DateTime Timestamp { get; }
    public string RecognizedText { get; }
    public float Confidence { get; }

    public RecognitionLogItem(DateTime timestamp, string recognizedText, float confidence)
    {
        Timestamp = timestamp;
        RecognizedText = recognizedText;
        Confidence = confidence;
    }

    public override string ToString()
    {
        return $"[{Timestamp:HH:mm:ss}] (%{Confidence * 100:F0}) {RecognizedText}";
    }
}
