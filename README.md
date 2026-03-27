# Industrial IoT Real-Time Monitoring System 🚀

A robust, end-to-end Industrial IoT (IIoT) solution designed for real-time machine telemetry and anomaly detection. This project demonstrates a complete data pipeline from simulated industrial sensors to a live web dashboard.

## 🏗 System Architecture


The system consists of four main layers:
1. **Edge Layer (Python):** Simulates industrial machines (CNC, Robodrill, etc.) sending telemetry data (Temperature, Vibration, Power) via MQTT.
2. **Connectivity Layer (MQTT):** Uses HiveMQ as a high-performance message broker to handle asynchronous data streams.
3. **Processing Layer (.NET 9):** A dedicated Background Worker Service that subscribes to MQTT topics, processes incoming JSON, and persists data to MySQL using Dapper for high-speed I/O.
4. **Presentation Layer (Vue.js 3):** A modern dashboard featuring real-time data synchronization and live trend charts using ApexCharts.

## 🛠 Tech Stack
- **Languages:** C# (.NET 9), Python 3.x, JavaScript (Vue.js)
- **Communication:** MQTT Protocol (MQTTnet & Paho-MQTT)
- **Database:** MySQL (Relational Data Store)
- **ORM:** Dapper (Micro-ORM for performance)
- **Frontend:** Vue 3 (Vite), Axios, ApexCharts

## 🚀 Key Features
- **Asynchronous Data Ingestion:** Non-blocking MQTT subscriber built with .NET BackgroundService.
- **Anomaly Detection Logic:** Backend identifies critical temperature spikes (>85°C) in real-time.
- **Live Visualizations:** Smooth, reactive charts showing machine performance trends.
- **Industrial Grade Schema:** Optimized MySQL indexing for high-frequency time-series data.

## 📖 How to Run
1. **Database:** Execute `database/init_db.sql` in your MySQL instance.
2. **Simulator:** Run `python simulator/main.py` (ensure `paho-mqtt` is installed).
3. **Backend:** Run `dotnet run` inside the `backend-api/IndustrialApi` folder.
4. **Frontend:** Run `npm run dev` inside the `dashboard-web` folder.

---
Developed by **Roy Antoni Siregar** *Informatics Engineering | Backend & Full-Stack Engineer*