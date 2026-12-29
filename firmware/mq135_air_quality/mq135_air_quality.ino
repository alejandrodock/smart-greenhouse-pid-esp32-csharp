#define MQ135_DOUT_PIN 35 // Pin digital de la ESP32 donde está conectado el DOUT del MQ135

void setup() {
  Serial.begin(115200);
  
  // Configurar el pin D0 como entrada
  pinMode(MQ135_DOUT_PIN, INPUT);
}

void loop() {
  // Leer el estado del pin D0 (digital)
  int gasDetected = digitalRead(MQ135_DOUT_PIN);
  
  // Evaluar el nivel de gas
  if (gasDetected == HIGH) {
    Serial.println("Nivel de gas dentro de límites normales.");
  } else {
    Serial.println("¡Alerta: Nivel alto de gas detectado!");
  }

  delay(1000); // Esperar 1 segundo antes de la próxima lectura
}
