<template>
  <v-container class="fill-height">
    <v-row align="center" justify="center">
      <v-col cols="12" md="6" class="text-center">
        <v-card class="pa-4">
          <v-card-title class="justify-center">
            <h1 class="headline mb-4">Remote Control</h1>
          </v-card-title>
          <v-card-text>
            <p class="mb-4">
              Connection Status: 
              <v-chip :color="connectionColor" dark>{{ connectionStatus }}</v-chip>
            </p>
            <v-btn
              x-large
              color="primary"
              @click="startDraw"
              :disabled="connectionStatus !== 'Connected' || isLoading"
              :loading="isLoading"
            >
              Start The Draw
            </v-btn>
            <v-snackbar v-model="snackbar" :timeout="2000" color="success">
              Draw command sent!
            </v-snackbar>
          </v-card-text>
        </v-card>
      </v-col>
    </v-row>
  </v-container>
</template>

<script setup>
import { ref, onMounted, onUnmounted, computed } from 'vue';
import signalrService from '../services/signalr';

const connectionStatus = ref('Connecting...');
const isLoading = ref(false);
const snackbar = ref(false);

const connectionColor = computed(() => {
  switch (connectionStatus.value) {
    case 'Connected':
      return 'success';
    case 'Disconnected':
      return 'error';
    default:
      return 'warning';
  }
});

const startDraw = async () => {
  isLoading.value = true;
  try {
    await signalrService.invokeStartDrawing();
    snackbar.value = true;
  } catch (err) {
    console.error('Failed to send start draw command', err);
  } finally {
    isLoading.value = false;
  }
};

onMounted(async () => {
  try {
    await signalrService.startConnection();
    connectionStatus.value = 'Connected';
    
    signalrService.connection.onclose(() => {
      connectionStatus.value = 'Disconnected';
    });
    signalrService.connection.onreconnecting(() => {
        connectionStatus.value = 'Reconnecting...';
    });
    signalrService.connection.onreconnected(() => {
        connectionStatus.value = 'Connected';
    });

  } catch (err) {
    console.error('SignalR Connection Failed: ', err);
    connectionStatus.value = 'Disconnected';
  }
});

onUnmounted(() => {
  // Disconnect when the component is destroyed to clean up resources
  signalrService.stopConnection();
});
</script>

<style scoped>
.headline {
  font-weight: 500;
}
</style>
