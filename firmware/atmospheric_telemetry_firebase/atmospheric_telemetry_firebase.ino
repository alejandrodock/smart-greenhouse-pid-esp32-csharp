#include <WiFi.h>
#include <FirebaseESP32.h>
#include <DHT.h>
#include <Wire.h>
#include <Adafruit_BMP280.h>
#include <AHT10.h>
#include <addons/TokenHelper.h>
#include <addons/RTDBHelper.h>

// Wi-Fi and Firebase credentials loaded from secrets.h (copy secrets.example.h -> secrets.h)
#include "secrets.h"

// Pines y configuraciones del sensor DHT11
#define DHTPIN 23 // Cambiado al pin 23 de la ESP32
#define DHTTYPE DHT11
DHT dht(DHTPIN, DHTTYPE);

// Objetos para los sensores AHT20 y BMP280
Adafruit_BMP280 bmp; // Sensor BMP280
AHT10 myAHT20(AHT10_ADDRESS_0X38, AHT20_SENSOR); // Sensor AHT20

// Objetos de Firebase y WiFi
FirebaseData fbdo;
FirebaseAuth auth;
FirebaseConfig config;

unsigned long sendDataPrevMillis = 0; // Para controlar la frecuencia de envío

void connectToWiFi() {
  Serial.print("Conectando a WiFi");
  WiFi.begin(WIFI_SSID, WIFI_PASSWORD);
  while (WiFi.status() != WL_CONNECTED) {
    Serial.print(".");
    delay(100);
  }
  Serial.println();
  Serial.print("Conectado con IP:");
  Serial.println(WiFi.localIP());
}

void setupFirebase() {
  Serial.printf("Firebase Client v%s\n\n", FIREBASE_CLIENT_VERSION);

  config.api_key = API_KEY;
  auth.user.email = USER_EMAIL;
  auth.user.password = USER_PASSWORD;
  config.database_url = DATABASE_URL;
  config.token_status_callback = tokenStatusCallback; // Obtener notificaciones del estado del token

  Firebase.reconnectNetwork(true);
  fbdo.setBSSLBufferSize(4096, 1024);
  Firebase.begin(&config, &auth);
  Firebase.setDoubleDigits(5);

  Serial.println("Conectado a Firebase");
}

void sendDHTDataToFirebase() {
  // Leer sensor DHT11
  float humedad = dht.readHumidity();
  float temperatura = dht.readTemperature();

  // Verificar si las lecturas son válidas
  if (isnan(temperatura) || isnan(humedad)) {
    Serial.println("Error al leer los datos del sensor DHT11.");
    return;
  }

  // Enviar datos a Firebase
  if (Firebase.ready() && (millis() - sendDataPrevMillis > 400 || sendDataPrevMillis == 0)) {
    sendDataPrevMillis = millis();

    Serial.printf("Temperatura: %.2f°C, Humedad: %.2f%%\n", temperatura, humedad);

    // Enviar temperatura a Firebase
    if (Firebase.setFloat(fbdo, "/sMeteorologicos/DHT11/Temp", round(temperatura * 100) / 100.0)) {
      Serial.println("Datos de temperatura enviados correctamente.");
    } else {
      Serial.printf("Error enviando temperatura: %s\n", fbdo.errorReason().c_str());
    }

    // Enviar humedad a Firebase
    if (Firebase.setFloat(fbdo, "/sMeteorologicos/DHT11/Hum", round(humedad * 100) / 100.0)) {
      Serial.println("Datos de humedad enviados correctamente.");
    } else {
      Serial.printf("Error enviando humedad: %s\n", fbdo.errorReason().c_str());
    }
  }
}

void sendAHT20BMP280DataToFirebase() {
  // Leer datos del AHT20 y BMP280
  float temperaturaAHT20 = myAHT20.readTemperature()/11;
  float humedadAHT20 = myAHT20.readHumidity()/11;
  float presionBMP280 = bmp.readPressure() / 100.0F; // Convertir presión a hPa con dos decimales de precisión

  // Verificar si las lecturas son válidas
  if (isnan(temperaturaAHT20) || isnan(humedadAHT20) || isnan(presionBMP280)) {
    Serial.println("Error al leer los datos de los sensores AHT20 o BMP280.");
    return;
  }

  // Enviar datos a Firebase
  if (Firebase.ready() && (millis() - sendDataPrevMillis > 400 || sendDataPrevMillis == 0)) {
    sendDataPrevMillis = millis();

    // Imprimir los datos en el monitor serie
    Serial.printf("Temperatura AHT20: %.2f°C, Humedad AHT20: %.2f%%, Presión BMP280: %.2f hPa\n",
                  temperaturaAHT20, humedadAHT20, presionBMP280);

    // Enviar datos del AHT20 a Firebase
    if (Firebase.setFloat(fbdo, "/sMeteorologicos/AHT20/Temp", round(temperaturaAHT20 * 100) / 100.0)) {
      Serial.println("Temperatura del AHT20 enviada correctamente.");
    } else {
      Serial.printf("Error enviando temperatura del AHT20: %s\n", fbdo.errorReason().c_str());
    }

    if (Firebase.setFloat(fbdo, "/sMeteorologicos/AHT20/Hum", round(humedadAHT20 * 100) / 100.0)) {
      Serial.println("Humedad del AHT20 enviada correctamente.");
    } else {
      Serial.printf("Error enviando humedad del AHT20: %s\n", fbdo.errorReason().c_str());
    }

    // Enviar datos del BMP280 a Firebase (solo presión)
    if (Firebase.setFloat(fbdo, "/sMeteorologicos/BMP280/Presion", round(presionBMP280 * 100) / 100.0)) {
      Serial.println("Presión del BMP280 enviada correctamente.");
    } else {
      Serial.printf("Error enviando presión del BMP280: %s\n", fbdo.errorReason().c_str());
    }
  }
}

void setup() {
  Serial.begin(115200);
  connectToWiFi();
  setupFirebase();
  dht.begin(); // Inicializar el sensor DHT11

  // Inicializar el sensor AHT20
  while (myAHT20.begin() != true) {
    Serial.println(F("AHT20 no está conectado o falla en la calibración"));
    delay(5000);
  }
  Serial.println(F("AHT20 OK"));

  // Inicializar el sensor BMP280
  if (!bmp.begin()) {
    Serial.println(F("No se pudo encontrar un sensor BMP280 válido, ¡verifique el cableado!"));
    while (1);
  }

  // Configuración por defecto según la hoja de datos
  bmp.setSampling(Adafruit_BMP280::MODE_NORMAL,    // Modo de operación
                  Adafruit_BMP280::SAMPLING_X2,    // Muestreo de temperatura
                  Adafruit_BMP280::SAMPLING_X16,   // Muestreo de presión
                  Adafruit_BMP280::FILTER_X16,     // Filtrado
                  Adafruit_BMP280::STANDBY_MS_500);// Tiempo de espera
}

void loop() {
  if (WiFi.status() != WL_CONNECTED) {
    Serial.println("Reconectando a WiFi...");
    connectToWiFi();
  }
  sendDHTDataToFirebase(); // Enviar datos del DHT11
  sendAHT20BMP280DataToFirebase();
  delay(1000);
}


