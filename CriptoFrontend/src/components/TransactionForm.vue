<template>
  <div class="container">
    <h2>{{ editingId ? 'Editar' : 'Nueva' }} Transacción</h2>
    
    <form @submit.prevent="submitForm">
      <div>
        <label>Tipo:</label>
        <select v-model="form.action" required>
          <option value="purchase">Compra</option>
          <option value="sale">Venta</option>
        </select>
      </div>

      <div>
        <label>Criptomoneda:</label>
        <select v-model="form.cryptoCode" required>
          <option value="btc">Bitcoin</option>
          <option value="usdc">USDC</option>
          <option value="eth">Ethereum</option>
        </select>
      </div>

      <div v-if="currentPrice > 0">
        <label>Precio Unitario (ARS):</label>
        <p style="font-size: 16px; color: #007bff; font-weight: bold;">
          ${{ currentPrice.toLocaleString('es-AR', { minimumFractionDigits: 2 }) }}
        </p>
      </div>

      <div>
        <label>Cantidad:</label>
        <input 
          v-model.number="form.cryptoAmount" 
          type="number" 
          step="0.00001"
          placeholder="0.5"
          required
        />
      </div>

      <div v-if="!editingId && totalPrice > 0">
        <label>Total a Pagar (ARS):</label>
        <p style="font-size: 20px; color: #28a745; font-weight: bold;">
          ${{ totalPrice.toLocaleString('es-AR', { minimumFractionDigits: 2 }) }}
        </p>
      </div>

      <div v-if="editingId">
        <label>Dinero (ARS):</label>
        <input
          v-model.number="form.money"
          type="number"
          step="0.01"
          min="0"
          required
        />
      </div>

      <div>
        <label>Fecha y Hora:</label>
        <input 
          v-model="form.datetime" 
          type="datetime-local"
          required
        />
      </div>

      <div class="buttons">
        <button type="submit">{{ editingId ? 'Actualizar' : 'Guardar' }}</button>
        <button type="button" @click="resetForm">Cancelar</button>
      </div>

      <p v-if="error" class="error">{{ error }}</p>
      <p v-if="success" class="success">¡Transacción guardada!</p>
    </form>
  </div>
</template>

<script>
import { api, getCryptoPrice } from '../services/api';

export default {
  props: {
    editingId: Number
  },
  data() {
    return {
      form: {
        action: 'purchase',
        cryptoCode: 'btc',
        cryptoAmount: null,
        money: null,
        datetime: this.getLocalDateTime()
      },
      currentPrice: 0,
         unitPrice: 0,
      error: '',
      success: ''
    };
  },
  computed: {
    totalPrice() {
      if (!this.form.cryptoAmount || this.form.cryptoAmount <= 0) {
        return 0;
      }
      return this.form.cryptoAmount * this.currentPrice;
    }
  },
  async mounted() {
    if (this.editingId) {
      await this.loadTransaction(this.editingId);
    } else {
      this.fetchPrice();
    }
  },
  watch: {
    editingId: {
      async handler(newId) {
        if (newId) {
          await this.loadTransaction(newId);
        } else {
          this.resetForm();
        }
      }
    },
    'form.cryptoCode': function() {
      this.fetchPrice();
    },
       'form.cryptoAmount': function(newAmount, oldAmount) {
     if (!this.editingId || !this.unitPrice) return;
     if (oldAmount == null || !newAmount) return;
     this.form.money = Number((newAmount * this.unitPrice).toFixed(2));
   }
  },
  methods: {
    async submitForm() {
      this.error = '';
      this.success = '';

      if (this.form.cryptoAmount <= 0) {
        this.error = 'La cantidad debe ser mayor a 0';
        return;
      }

      try {
        const dateObj = new Date(this.form.datetime);
        const data = {
          cryptoCode: this.form.cryptoCode,
          action: this.form.action,
          cryptoAmount: this.form.cryptoAmount,
          datetime: dateObj.toISOString()
        };

        if (this.editingId) {
          await api.updateTransaction(this.editingId, {
            cryptoCode: data.cryptoCode,
            action: data.action,
            cryptoAmount: data.cryptoAmount,
            money: this.form.money,
            dateTime: data.datetime
          });
        } else {
          await api.createTransaction(data);
        }

        this.success = true;
        setTimeout(() => {
          this.$emit('saved');
          this.resetForm();
        }, 1000);
      } catch (err) {
        this.error = err.response?.data || 'Error al guardar';
      }
    },
    
    async loadTransaction(id) {
      try {
        const transaction = await api.getTransaction(id);
        const isoString = transaction.dateTime.endsWith('Z') || transaction.dateTime.includes('+')
          ? transaction.dateTime
          : `${transaction.dateTime}Z`;
        this.form = {
          action: transaction.action,
          cryptoCode: transaction.cryptoCode,
          cryptoAmount: transaction.cryptoAmount,
          money: transaction.money,
          datetime: this.getLocalDateTime(new Date(isoString))
        };
        this.unitPrice = transaction.cryptoAmount > 0
     ? transaction.money / transaction.cryptoAmount
     : 0;
        await this.fetchPrice();
      } catch (err) {
        this.error = 'Error al cargar transacción';
      }
    },

    async fetchPrice() {
      if (!this.form.cryptoCode) return;
      this.currentPrice = await getCryptoPrice(this.form.cryptoCode);
    },

    resetForm() {
      this.form = {
        action: 'purchase',
        cryptoCode: 'btc',
        cryptoAmount: null,
        money: null,
        datetime: this.getLocalDateTime()
      };
      this.currentPrice = 0;
      this.$emit('cancel-edit');
    },

    getLocalDateTime(date = new Date()) {
      const year = date.getFullYear();
      const month = String(date.getMonth() + 1).padStart(2, '0');
      const day = String(date.getDate()).padStart(2, '0');
      const hours = String(date.getHours()).padStart(2, '0');
      const minutes = String(date.getMinutes()).padStart(2, '0');
      return `${year}-${month}-${day}T${hours}:${minutes}`;
    }
  }
};
</script>

<style scoped>
</style>