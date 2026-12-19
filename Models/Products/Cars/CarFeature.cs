namespace Carfinty.Models.Products.Cars;

// Maşının imkanları (komplektasiyaya daxil olan əlavələr)
public enum CarFeature
{
    // Rahatlıq
    AirConditioner = 1,   // Kondisioner
    ClimateControl = 2,   // Klimat-kontrol
    LeatherSeats = 3,     // Dəri salon
    HeatedSeats = 4,      // Oturacaqların isidilməsi
    VentilatedSeats = 5,  // Oturacaqların ventilyasiyası
    Sunroof = 6,          // Lyuk
    PanoramicRoof = 7,    // Panoram dam
    KeylessEntry = 8,     // Açarsız giriş
    StartStopButton = 9,  // Start/Stop düyməsi
    CruiseControl = 10,   // Kruiz-kontrol

    // Təhlükəsizlik
    Abs = 11,             // ABS
    Esp = 12,             // ESP (sabitləşdirmə sistemi)
    Airbags = 13,         // Təhlükəsizlik yastıqları
    ParkingSensors = 14,  // Park sensorları
    RearCamera = 15,      // Arxa görüntü kamerası
    Camera360 = 16,       // 360° kamera
    BlindSpotMonitor = 17,// Kor nöqtə nəzarəti
    LaneAssist = 18,      // Zolaq köməkçisi

    // Multimedia və işıq
    Navigation = 19,      // Naviqasiya
    Bluetooth = 20,       // Bluetooth
    TouchScreen = 21,     // Sensor ekran
    LedHeadlights = 22,   // LED faralar
    RainSensor = 23,      // Yağış sensoru
    AlloyWheels = 24      // Yüngül lehimli disklər
}
