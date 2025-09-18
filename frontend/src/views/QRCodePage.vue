<template>
  <v-container class="fill-height">
    <v-row align="center" justify="center">
      <v-col cols="12" sm="8" md="4">
        <v-card class="elevation-12">
          <v-card-title class="text-center">
            <h1>Scan to Join</h1>
          </v-card-title>
          <v-card-text class="d-flex justify-center pa-2 pa-sm-4">
            <qrcode-vue :value="qrCodeUrl" :size="qrCodeSize" level="H" />
          </v-card-text>
          <v-card-actions class="justify-center">
            <v-btn color="primary" @click="goToDrawingPage">
              Go to Drawing
            </v-btn>
          </v-card-actions>
        </v-card>
      </v-col>
    </v-row>
  </v-container>
</template>

<script setup>
import { ref, onMounted, computed } from 'vue';
import { useRouter } from 'vue-router';
import QrcodeVue from 'qrcode.vue';
import { useDisplay } from 'vuetify';

const router = useRouter();
const qrCodeUrl = ref('');
const { name } = useDisplay();

const qrCodeSize = computed(() => {
  // Adjust QR code size based on screen size for better responsiveness
  switch (name.value) {
    case 'xs': return 220;
    case 'sm': return 280;
    default: return 300;
  }
});

onMounted(() => {
  qrCodeUrl.value = `${window.location.origin}/register`;
});

const goToDrawingPage = () => {
  router.push('/drawing');
};
</script>

<style scoped>
.v-card-title h1 {
  font-size: 1.5rem;
  font-weight: 500;
}
.v-card-actions {
  padding-bottom: 16px;
}
</style>
