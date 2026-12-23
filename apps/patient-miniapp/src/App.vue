<script lang="ts">
import { clearPatientSession } from './api/patient'
import { registerFeatureNavigationGuard } from './utils/feature'

export default {
  onLaunch() {
    registerFeatureNavigationGuard()
    console.info('[HospitalPatient] patient identity demo mode')
  },
  onHide() {
    // End the in-memory patient session when the mini-program is closed or backgrounded.
    clearPatientSession()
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
