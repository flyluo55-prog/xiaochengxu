<script lang="ts">
export default {
  onLaunch() {
    console.info('[HospitalPatient] patient identity demo mode')
  },
  onHide() {
    // End the in-memory patient session when the mini-program is closed or backgrounded.
    const patient = require('./api/patient') as typeof import('./api/patient')
    patient.clearPatientSession()
  }
}
</script>

<style lang="scss">
page {
  background: #f5f7fa;
  color: #1f2937;
  font-family: -apple-system, BlinkMacSystemFont, "Segoe UI", "PingFang SC", "Microsoft YaHei", sans-serif;
}

view, text {
  box-sizing: border-box;
}

button::after {
  border: 0;
}
</style>
