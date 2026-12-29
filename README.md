# Smart Greenhouse PID & Weather Telemetry System (ESP32 + Firebase + C# .NET MVC)

[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)
[![Hardware](https://img.shields.io/badge/MCU-ESP32-E7352C.svg)](#esp32-firmware-modules)
[![Desktop](https://img.shields.io/badge/Desktop-C%23%20.NET%20MVC-512BD4.svg)](#desktop-supervision-applications-c-net)
[![Cloud](https://img.shields.io/badge/Telemetry-Firebase%20RTDB%20%2B%20SQL%20Server-FFCA28.svg)](#system-architecture)

An end-to-end IoT environmental monitoring and actuator control platform combining **ESP32 multi-sensor telemetry firmware**, **Firebase Realtime Database synchronization**, and **C# .NET WinForms MVC desktop supervision** backed by **SQL Server** for role-based operator access and historical record management.

---

## System Architecture

```mermaid
flowchart LR
    subgraph EDGE["ESP32 Sensor & Actuator Node"]
        S1["AHT20 + BMP280 (I2C)<br/>Temp · Humidity · Pressure"]
        S2["DHT11 (GPIO 23)<br/>Redundant Temp & RH"]
        S3["TEMT6000 (ADC GPIO 34)<br/>Ambient Luminosity (lux)"]
        S4["MQ-135 (GPIO 35)<br/>Air Quality / CO2 Alert"]
        ACT["Ventilation Servo (GPIO 2)<br/>& Relay Actuators"]
    end

    subgraph CLOUD["Cloud Sync & Storage"]
        FB["Firebase Realtime Database<br/>/sMeteorologicos/* & /Actuadores/*"]
        SQL["SQL Server (SQLEXPRESS)<br/>Operators · Roles · Stored Procs"]
    end

    subgraph DESKTOP["C# .NET WinForms MVC Console"]
        CTRL["CONTROLADOR<br/>ConexionDB · CLogin · CEmpleados"]
        MOD["MODELO (FireSharp)<br/>MTemperatura · MHumedad · MLuminosidad"]
        UI["VISTA (WinForms)<br/>Live Gauges · Charts · Setpoint Control"]
    end

    S1 & S2 & S3 & S4 --> FB
    FB --> ACT
    FB <--> MOD
    SQL <--> CTRL
    MOD & CTRL --> UI
```

---

## Repository Structure

```text
smart-greenhouse-pid-esp32-csharp/
├── firmware/
│   ├── atmospheric_telemetry_firebase/   # ESP32 Wi-Fi + Firebase RTDB node (DHT11, AHT20, BMP280)
│   │   ├── atmospheric_telemetry_firebase.ino
│   │   └── secrets.example.h             # Template for local Wi-Fi & Firebase credentials
│   ├── mq135_air_quality/                # MQ-135 digital gas threshold monitor (GPIO 35)
│   ├── temt6000_luminosity/              # TEMT6000 12-bit ADC to lux phototransistor readout (GPIO 34)
│   └── ventilation_servo_control/        # ESP32Servo louver / vent sweep actuator (GPIO 2)
├── desktop-app/
│   ├── greenhouse-pid-mvc/               # C# .NET MVC greenhouse HMI (Login, Roles, Setpoints, Charts)
│   └── weather-station-mvc/              # C# .NET MVC meteorological station telemetry & actuator client
├── LICENSE
└── README.md
```

---

## ESP32 Firmware Modules

| Module | Sensor / Actuator | ESP32 Pin | Telemetry / Control Function |
|---|---|---|---|
| `atmospheric_telemetry_firebase` | DHT11, AHT20, BMP280 | GPIO 23, I2C (`SDA`/`SCL`) | Publishes temperature (°C), humidity (%), and barometric pressure (hPa) to `/sMeteorologicos/*` |
| `temt6000_luminosity` | TEMT6000 ambient light | GPIO 34 (12-bit ADC) | Converts photocurrent across 10 kΩ load resistor directly to lux |
| `mq135_air_quality` | MQ-135 gas module | GPIO 35 (Digital In) | Monitors air-quality threshold alert state over serial |
| `ventilation_servo_control` | Standard PWM Servo | GPIO 2 | Sweeps ventilation louver actuator between 0° and 180° |

### Firmware Setup (Security-First)

1. Copy `firmware/atmospheric_telemetry_firebase/secrets.example.h` to `secrets.h` *(ignored by Git)*.
2. Fill in your local Wi-Fi SSID/password, Firebase Web API key, RTDB URL, and operator email/password.
3. Install `FirebaseESP32`, `DHT sensor library`, `Adafruit BMP280`, `AHT10`, and `ESP32Servo` in Arduino IDE or PlatformIO, then flash to an ESP32 DevKit.

---

## Desktop Supervision Applications (C# .NET)

Both Visual Studio solutions follow a 3-layer **MVC** separation (`MODELO`, `CONTROLADOR`, `VISTA`):

- **Role-Based Authentication (`frm_Login`, `CLogin`):** Connects to local SQL Server (`.\SQLEXPRESS`) to authenticate Engineers, Supervisors, and Maintenance Technicians and dispatch the corresponding workspace.
- **Live Telemetry & Actuator Dispatch (`MTemperatura`, `MHumedad`, `MLuminosidad`):** Polls Firebase Realtime Database asynchronously with automatic retry backoff, plotting live time-series trends and writing setpoint / ventilation / solar-tracker commands.
- **Configuration via Environment Variables:** No credentials are hardcoded in the repository. Set the following variables before launching:

```powershell
$env:FIREBASE_AUTH_SECRET = "YOUR_FIREBASE_AUTH_SECRET"
$env:FIREBASE_BASE_PATH   = "https://YOUR_PROJECT_ID-default-rtdb.firebaseio.com/"
```

---

## Author & License

- **Author:** Ivan Alejandro Mendoza Mendoza — Electronics & Telecommunications Engineering / Industrial Informatics
- **License:** Released under the [MIT License](LICENSE).
