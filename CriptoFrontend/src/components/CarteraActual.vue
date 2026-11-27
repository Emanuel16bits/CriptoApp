<template>
  <div class="container">
    <h2>Mi cartera actual</h2>
    
    <p v-if="loading">Cargando cartera...</p>
    
    <table v-if="portfolio.length > 0">
      <thead>
        <tr>
          <th>Criptomoneda</th>
          <th>Cantidad</th>
          <th>Precio Actual (ARS)</th>
          <th>Valor Total (ARS)</th>
        </tr>
      </thead>
      <tbody>
        <tr v-for="coin in portfolio" :key="coin.cryptoCode">
          <td>{{ coin.cryptoCode.toUpperCase() }}</td>
          <td>{{ coin.amount.toFixed(8) }}</td>
          <td>${{ coin.price.toFixed(2) }}</td>
          <td>${{ coin.total.toFixed(2) }}</td>
        </tr>
      </tbody>
    </table>

    <div v-if="!loading" class="total">
      <h3>Total: ${{ grandTotal.toFixed(2) }}</h3>
    </div>

    <p v-if="!loading && portfolio.length === 0">No tienes criptomonedas. ¡Crea una transacción!</p>
  </div>
</template>

<script>
import { api } from '../services/api';

export default {
  data() {
    return {
      portfolio: [],
      loading: true,
      grandTotal: 0
    };
  },
  async mounted() {
    await this.loadCartera();
  },
  methods: {
    async loadCartera() {
      this.loading = true;
      try {
        const data = await api.getPortfolio();
        this.portfolio = data.items;
        this.grandTotal = data.grandTotal;
      } catch (err) {
        console.error('Error al cargar cartera:', err);
      } finally {
        this.loading = false;
      }
    }
  }
};
</script>

<style scoped>
.total {
  margin-top: 20px;
  padding: 20px;
  background: #d4edda;
  border-radius: 4px;
  text-align: center;
}

.total h3 {
  color: #155724;
  margin: 0;
}
</style>