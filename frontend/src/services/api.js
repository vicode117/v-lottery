import axios from 'axios';

const apiClient = axios.create({
  baseURL: 'https://localhost:7123/api', // Default .NET HTTPS port
  headers: {
    'Content-Type': 'application/json'
  }
});

export default {
  registerParticipant(deviceIdentifier) {
    return apiClient.post('/participants/register', { deviceIdentifier });
  },
  getParticipantCount() {
    return apiClient.get('/participants/count');
  },
  getWinner(drawNumber) {
    return apiClient.get(`/participants/winner/${drawNumber}`);
  }
};
