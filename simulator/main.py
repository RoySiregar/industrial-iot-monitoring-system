import paho.mqtt.client as mqtt
import json
import time
import random
import datetime

# --- Konfigurasi Broker ---
# Kita gunakan broker publik HiveMQ untuk testing tanpa install server MQTT sendiri
MQTT_BROKER = "broker.hivemq.com"
MQTT_PORT = 1883
MQTT_TOPIC = "factory/line1/machine1/data"

def on_connect(client, userdata, flags, rc):
    if rc == 0:
        print("✅ Terhubung ke MQTT Broker!")
    else:
        print(f"❌ Gagal konek, kode: {rc}")

client = mqtt.Client()
client.on_connect = on_connect

print(f"Mencoba menyambung ke {MQTT_BROKER}...")
client.connect(MQTT_BROKER, MQTT_PORT, 60)

# Loop Pengiriman Data
try:
    while True:
        # 1. Simulasi Logika Sensor
        # Secara normal suhu 60-70C, tapi 10% kemungkinan terjadi overheat (>90C)
        is_anomaly = random.random() > 0.9
        
        base_temp = 95.0 if is_anomaly else 65.0
        current_temp = round(base_temp + random.uniform(-2, 2), 2)
        current_vib = round(random.uniform(0.1, 0.8), 2) if not is_anomaly else round(random.uniform(1.5, 3.0), 2)
        
        # 2. Bungkus dalam JSON (Format yang disukai Backend .NET)
        payload = {
            "asset_id": 1,
            "asset_name": "CNC-Machine-01",
            "temperature": current_temp,
            "vibration": current_vib,
            "power_kwh": 15.4,
            "timestamp": datetime.datetime.now().isoformat()
        }

        # 3. Publish ke Broker
        result = client.publish(MQTT_TOPIC, json.dumps(payload))
        
        status = result[0]
        if status == 0:
            print(f"✔️ Terkirim [{MQTT_TOPIC}]: {payload}")
        else:
            print(f"⚠️ Gagal mengirim pesan ke {MQTT_TOPIC}")

        time.sleep(3) # Kirim data setiap 3 detik agar tidak terlalu padat

except KeyboardInterrupt:
    print("\nSimulator dihentikan.")
    client.disconnect()