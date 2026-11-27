<template>
  <div class="container">
    <h2>Historial de Transacciones</h2>
    
    <p v-if="loading">Cargando...</p>
    
    <table v-if="transactions.length > 0">
      <thead>
        <tr>
          <th>ID</th>
          <th>Tipo</th>
          <th>Criptomoneda</th>
          <th>Cantidad</th>
          <th>Dinero (ARS)</th>
          <th>Fecha</th>
          <th>Acciones</th>
        </tr>
      </thead>
      <tbody>
        <tr v-for="transaction in transactions" :key="transaction.id">
          <td>{{ transaction.id }}</td>
          <td>{{ transaction.action === 'purchase' ? 'Compra' : 'Venta' }}</td>
          <td>{{ transaction.cryptoCode.toUpperCase() }}</td>
          <td>{{ transaction.cryptoAmount }}</td>
          <td>${{ transaction.money.toFixed(2) }}</td>
          <td>{{ formatDate(transaction.dateTime) }}</td>
          <td>
            <button class="btn-small" @click="viewTransaction(transaction.id)">Ver</button>
            <button class="btn-small" @click="editTransaction(transaction.id)">Editar</button>
            <button class="btn-small btn-danger" @click="deleteTransaction(transaction.id)">Borrar</button>
          </td>
        </tr>
      </tbody>
    </table>

    <p v-else-if="!loading">No hay transacciones. ¡Crea una!</p>
  </div>
</template>

<script>
import { api } from '../services/api';

export default {
  data() {
    return {
      transactions: [],
      loading: true
    };
  },
  async mounted() {
    await this.loadTransactions();
  },
  methods: {
    async loadTransactions() {
      this.loading = true;
      try {
        this.transactions = await api.getTransactions();
      } catch (err) {
        console.error('Error al cargar transacciones:', err);
      } finally {
        this.loading = false;
      }
    },
    viewTransaction(id) {
      this.$emit('view', id);
    },
    editTransaction(id) {
      this.$emit('edit', id);
    },
    async deleteTransaction(id) {
      if (confirm('¿Estás seguro de que deseas eliminar?')) {
        try {
          await api.deleteTransaction(id);
          await this.loadTransactions();
        } catch (err) {
          alert('Error al eliminar');
        }
      }
    },
    formatDate(dateString) {
      if (!dateString) return '';

      const isoString = dateString.endsWith('Z') || dateString.includes('+') 
        ? dateString 
        : `${dateString}Z`;

      const date = new Date(isoString);

      return date.toLocaleString('es-AR', {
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

<style scoped>
.btn-small {
  padding: 5px 10px;
  margin: 0 5px;
  font-size: 14px;
}

.btn-danger {
  background: #dc3545;
}

.btn-danger:hover {
  background: #c82333;
}
</style>