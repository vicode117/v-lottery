<template>
  <v-container class="fill-height text-center">
    <v-row align="center" justify="center">
      <v-col>
        <h1 class="display-2 font-weight-bold mb-4">Lottery Draw</h1>

        <v-card class="mx-auto" max-width="500">
          <v-card-title class="headline">
            Total Participants: {{ participantCount }}
          </v-card-title>

          <v-divider></v-divider>

          <v-card-text>
            <div v-if="!winner" class="display-4 my-8 font-weight-bold">
              <span v-if="isDrawing">{{ currentNumber }}</span>
              <span v-else>?</span>
            </div>

            <div v-if="winner" class="winner-announcement my-8">
              <h2 class="subtitle-1">The winner is...</h2>
              <v-chip color="success" class="display-3 font-weight-bold" size="x-large">
                {{ winner.lotteryCode }}
              </v-chip>
            </div>
          </v-card-text>

          <v-card-actions class="justify-center pb-4">
            <div v-if="!isDrawing && !winner">
              Waiting for the draw to start...
            </div>
          </v-card-actions>
        </v-card>
      </v-col>
    </v-row>
  </v-container>
</template>

<script setup>
import { ref, onMounted, onUnmounted } from 'vue';
import api from '../services/api';
import signalrService from '../services/signalr';

const participantCount = ref(0);
const isDrawing = ref(false);
const currentNumber = ref(0);
const winner = ref(null);
let drawingInterval = null;

const fetchParticipantCount = async () => {
  try {
    const response = await api.getParticipantCount();
    participantCount.value = response.data.count;
  } catch (error) {
    console.error('Failed to get participant count:', error);
  }
};

const startDrawingProcess = async () => {
  if (isDrawing.value || winner.value || participantCount.value === 0) return;

  isDrawing.value = true;
  winner.value = null;
  
  const drawDuration = 3000; // 3 seconds for animation
  const intervalTime = 50; // update every 50ms
  
  drawingInterval = setInterval(() => {
    currentNumber.value = Math.floor(Math.random() * participantCount.value) + 1;
  }, intervalTime);

  setTimeout(async () => {
    clearInterval(drawingInterval);
    const drawNumber = Math.floor(Math.random() * participantCount.value) + 1;
    try {
      const response = await api.getWinner(drawNumber);
      winner.value = response.data;
    } catch (error) {
      console.error('Failed to get winner:', error);
      // Handle error, maybe show a message
    } finally {
      isDrawing.value = false;
    }
  }, drawDuration);
};


onMounted(async () => {
  await fetchParticipantCount();
  try {
    await signalrService.startConnection();
    signalrService.onStartDrawing(startDrawingProcess);
  } catch (error) {
    console.error("SignalR Connection Error: ", error);
  }
});

onUnmounted(() => {
  signalrService.offStartDrawing();
  if (drawingInterval) {
    clearInterval(drawingInterval);
  }
  // Optional: stop connection if not needed on other pages
  // signalrService.stopConnection();
});
</script>

<style scoped>
.display-4 {
  font-size: 6rem !important;
  line-height: 1;
}
.display-3 {
  font-size: 4rem !important;
  height: auto !important;
  padding: 16px 24px;
}
.winner-announcement .subtitle-1 {
  font-size: 1.5rem;
  margin-bottom: 1rem;
}
</style>
