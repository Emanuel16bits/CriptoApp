<template>
  <div class="container">
    <h2>Detalle de Transacción</h2>

    <p v-if="loading">Cargando...</p>
    <p v-if="error" class="error">{{ error }}</p>

    <table v-if="transaction">
      <tbody>
        <tr>
          <th>ID</th>
          <td>{{ transaction.id }}</td>
        </tr>
        <tr>
          <th>Tipo</th>
          <td>{{ transaction.action === 'purchase' ? 'Compra' : 'Venta' }}</td>
        </tr>
        <tr>
          <th>Criptomoneda</th>
          <td>{{ transaction.cryptoCode.toUpperCase() }}</td>
        </tr>
        <tr>
          <th>Cantidad</th>
          <td>{{ transaction.cryptoAmount }}</td>
        </tr>
        <tr>
          <th>Dinero (ARS)</th>
          <td>${{ transaction.money.toFixed(2) }}</td>
        </tr>
        <tr>
          <th>Fecha</th>
          <td>{{ formatDate(transaction.dateTime) }}</td>
        </tr>
      </tbody>
    </table>

    <div class="buttons">
      <button type="button" @click="$emit('back')">Volver</button>
      <button v-if="transaction" type="button" @click="$emit('edit', transaction.id)">Editar</button>
    </div>
  </div>
</template>

<script>
import { api } from '../services/api';

export default {
  props: {
    id: Number
  },
  data() {
    return {
      transaction: null,
      loading: true,
      error: ''
    };
  },
  async mounted() {
    try {
      this.transaction = await api.getTransaction(this.id);
    } catch (err) {
      this.error = 'Error al cargar la transacción';
    } finally {
      this.loading = false;
    }
  },
  methods: {
    formatDate(dateString) {
      if (!dateString) return '';
      const isoString = dateString.endsWith('Z') || dateString.includes('+')
        ? dateString
        : `${dateString}Z`;
      return new Date(isoString).toLocaleString('es-AR', {
        day: '2-digit',
        month: '2-digit',
        year: 'numeric',
        hour: '2-digit',
        minute: '2-digit',
        hour12: false
      });
    }
  }
};
</script>
