<template>
  <div id="app" class="app-wrapper">
    <nav>
      <ul>
        <li><a @click="currentPage = 'form'">Nueva Transacción</a></li>
        <li><a @click="currentPage = 'historial'">Historial</a></li>
        <li><a @click="currentPage = 'cartera'">Mi Cartera</a></li>
      </ul>
    </nav>

    <div class="main-content">
      <TransactionForm 
        v-if="currentPage === 'form'"
        :editingId="editingId"
        @saved="onTransactionSaved"
        @cancel-edit="onCancelEdit"
      />

      <TransactionList 
        v-if="currentPage === 'historial'"
        :key="refreshKey"
        @view="onViewTransaction"
        @edit="onEditTransaction"
      />

      <TransactionDetail
        v-if="currentPage === 'detalle'"
        :id="viewingId"
        @back="currentPage = 'historial'"
        @edit="onEditTransaction"
      />

      <CarteraActual 
        v-if="currentPage === 'cartera'"
        :key="refreshKey"
      />
    </div>
  </div>
</template>

<script>
import TransactionForm from './components/TransactionForm.vue';
import TransactionList from './components/TransactionList.vue';
import TransactionDetail from './components/TransactionDetail.vue';
import CarteraActual from './components/CarteraActual.vue';

export default {
  components: {
    TransactionForm,
    TransactionList,
    TransactionDetail,
    CarteraActual
  },
  data() {
    return {
      currentPage: 'form',
      editingId: null,
      viewingId: null,
      refreshKey: 0
    };
  },
  methods: {
    onTransactionSaved() {
      this.editingId = null;
      this.refreshKey += 1;
      this.currentPage = 'historial';
    },
    onViewTransaction(id) {
      this.viewingId = id;
      this.currentPage = 'detalle';
    },
    onEditTransaction(id) {
      this.editingId = id;
      this.currentPage = 'form';
    },
    onCancelEdit() {
      this.editingId = null;
    }
  }
};
</script>

<style>
* {
  margin: 0;
  padding: 0;
  box-sizing: border-box;
}

html, body, #app {
  width: 100%;
  height: 100%;
  margin: 0;
  padding: 0;
}

.app-wrapper {
  min-height: 100vh;
  background: linear-gradient(135deg, #0f2027 0%, #203a43 50%, #2c5364 100%);
  background-attachment: fixed;
}

nav {
  background: linear-gradient(135deg, #2c3e50 0%, #34495e 100%);
  color: white;
  padding: 0;
  margin: 0;
  box-shadow: 0 4px 15px rgba(0, 0, 0, 0.2);
  position: sticky;
  top: 0;
  z-index: 100;
}

nav ul {
  list-style: none;
  display: flex;
  justify-content: center;
  gap: 0;
  margin: 0;
  padding: 0;
}

nav li {
  flex: 1;
  text-align: center;
}

nav a {
  color: white;
  text-decoration: none;
  cursor: pointer;
  font-weight: 600;
  display: block;
  padding: 18px 25px;
  transition: all 0.3s ease;
  border-bottom: 3px solid transparent;
}

nav a:hover {
  background: rgba(255, 255, 255, 0.1);
  border-bottom-color: #667eea;
}

.main-content {
  max-width: 1000px;
  margin: 0 auto;
  padding: 20px;
}
</style>