<template>
  <div class="dashboard">
    <header>
      <h1>🚀 Industrial IoT Monitor</h1>
      <div class="status-badge" :class="latest.temperature > 85 ? 'danger' : 'safe'">
        System: {{ latest.temperature > 85 ? 'CRITICAL' : 'NORMAL' }}
      </div>
    </header>

    <div class="grid">
      <div class="card">
        <h3>Current Temp</h3>
        <p class="value">{{ latest.temperature ?? 0 }}°C</p>
      </div>
      <div class="card">
        <h3>Vibration</h3>
        <p class="value">{{ latest.vibration ?? 0 }} mm/s</p>
      </div>
    </div>

    <div class="chart-container">
      <apexchart 
        type="line" 
        height="350" 
        :options="chartOptions" 
        :series="series"
      ></apexchart>
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue'
import axios from 'axios'

const latest = ref({})
const series = ref([{ name: 'Temperature', data: [] }])

const chartOptions = {
  chart: { id: 'realtime', animations: { enabled: true } },
  stroke: { curve: 'smooth' },
  colors: ['#00E396'],
  xaxis: { type: 'datetime' }
}

const fetchData = async () => {
  try {
    const res = await axios.get('/api/sensor/history')
    // Update Latest Card
    latest.value = res.data[0]
    
    // Update Chart
    series.value[0].data = res.data.map(d => ({
      x: new Date(d.created_at).getTime(),
      y: d.temperature
    })).reverse()
  } catch (err) {
    console.error("Gagal ambil data", err)
  }
}

onMounted(() => {
  fetchData()
  setInterval(fetchData, 3000) // Refresh data tiap 3 detik
})
</script>

<style>
.dashboard { padding: 20px; font-family: sans-serif; background: #1e1e1e; color: white; min-height: 100vh; }
header { display: flex; justify-content: space-between; align-items: center; border-bottom: 1px solid #444; padding-bottom: 10px; }
.grid { display: grid; grid-template-columns: 1fr 1fr; gap: 20px; margin-top: 20px; }
.card { background: #2d2d2d; padding: 20px; border-radius: 8px; text-align: center; }
.value { font-size: 2.5rem; font-weight: bold; color: #00E396; }
.danger { background: #ff4d4d; color: white; padding: 5px 15px; border-radius: 20px; }
.safe { background: #00E396; color: #1e1e1e; padding: 5px 15px; border-radius: 20px; }
.chart-container { margin-top: 30px; background: #2d2d2d; padding: 20px; border-radius: 8px; }
</style>