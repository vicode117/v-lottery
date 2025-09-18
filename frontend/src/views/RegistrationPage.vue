<template>
  <v-container class="fill-height">
    <v-row align="center" justify="center">
      <v-col cols="12" sm="8" md="4">
        <v-card class="elevation-12 text-center">
          <template v-if="lotteryCode">
            <v-card-title>
              <h1>Your Lottery Code</h1>
            </v-card-title>
            <v-card-text>
              <v-chip color="primary" label class="ma-4 text-h4">
                {{ lotteryCode }}
              </v-chip>
            </v-card-text>
            <v-card-subtitle>
              Please keep this code for the draw.
            </v-card-subtitle>
          </template>
          <template v-else>
            <v-card-text class="pa-8">
              <v-progress-circular indeterminate color="primary" size="64" />
              <p v-if="error" class="text-red mt-4">{{ error }}</p>
              <p v-else class="mt-4">Getting your code...</p>
            </v-card-text>
          </template>
        </v-card>
      </v-col>
    </v-row>
  </v-container>
</template>

<script setup>
import { ref, onMounted } from 'vue';
import api from '../services/api';

const lotteryCode = ref(null);
const error = ref(null);

onMounted(async () => {
  try {
    const deviceIdentifier = navigator.userAgent;
    const response = await api.registerParticipant(deviceIdentifier);
    lotteryCode.value = response.data.lotteryCode;
  } catch (err) {
    console.error('Failed to register participant:', err);
    error.value = 'Could not retrieve lottery code. Please try again later.';
  }
});
</script>

<style scoped>
.v-card-title h1 {
  font-size: 1.5rem;
  font-weight: 500;
}
.v-card-subtitle {
  padding-bottom: 16px;
}
</style>
