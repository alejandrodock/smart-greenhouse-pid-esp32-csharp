#define TEMT6000_PIN 34 // Pin ADC de la ESP32 donde está conectado el sensor TEMT6000
#define VOLTAGE_REF 3.3  // Voltaje de referencia de la ESP32 (3.3V)
#define ADC_RESOLUTION 4095 // Resolución del ADC de la ESP32 (12 bits)

// Constante para convertir el voltaje a lux según la sensibilidad del sensor TEMT6000
#define RESISTOR_LOAD 10000 // Resistencia de carga en ohmios (10k ohmios)
#define CURRENT_PER_LUX 0.000001 // Corriente por lux en amperios (1 µA)

void setup() {
  Serial.begin(115200);
  Serial.println("Iniciando Sensor TEMT6000...");
}

void loop() {
  // Leer el valor analógico del sensor TEMT6000
  int analogValue = analogRead(TEMT6000_PIN);

  // Convertir el valor analógico a voltaje
  float voltage = analogValue * (VOLTAGE_REF / ADC_RESOLUTION);

  // Convertir el voltaje a lux
  float current = voltage / RESISTOR_LOAD; // Corriente medida en amperios
  float lux = current / CURRENT_PER_LUX;   // Convertir la corriente a lux

  // Mostrar el valor leído en el Monitor Serie
  Serial.print("Valor analógico: ");
  Serial.print(analogValue);
  Serial.print("  Voltaje: ");
  Serial.print(voltage);
  Serial.print(" V  Lux: ");
  Serial.print(lux);
  Serial.println(" lx");

  delay(1000); // Esperar 1 segundo antes de la próxima lectura
}

