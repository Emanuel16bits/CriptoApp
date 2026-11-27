import axios from 'axios';

const BASE_URL = 'http://localhost:5277/api';
const API_URL = `${BASE_URL}/transactions`;

export async function getCryptoPrice(cryptoCode) {
  try {
    const response = await fetch(`https://criptoya.com/api/satoshitango/${cryptoCode}/ars`);
    const data = await response.json();
    return data.bid || 0;
  } catch (err) {
    console.error(`Error al obtener precio de ${cryptoCode}:`, err);
    return 0;
  }
}

export const api = {
  getTransactions: async () => {
    const response = await axios.get(API_URL);
    return response.data;
  },

  getTransaction: async (id) => {
    const response = await axios.get(`${API_URL}/${id}`);
    return response.data;
  },

  createTransaction: async (data) => {
    const response = await axios.post(API_URL, data);
    return response.data;
  },

  updateTransaction: async (id, data) => {
    const response = await axios.patch(`${API_URL}/${id}`, data);
    return response.data;
  },

  deleteTransaction: async (id) => {
    await axios.delete(`${API_URL}/${id}`);
  },

  getPortfolio: async () => {
    const response = await axios.get(`${BASE_URL}/portfolio`);
    return response.data;
  }
};