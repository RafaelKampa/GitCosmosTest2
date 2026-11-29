<script setup lang="ts">
import { computed, ref } from 'vue';

interface Product {
  code: string;
  name: string;
  available: number;
  minimum: number;
}

const products = ref<Product[]>([
  { code: 'KEY-01', name: 'Cosmic keyboard', available: 12, minimum: 5 },
  { code: 'MOU-02', name: 'Orbital mouse', available: 3, minimum: 8 },
  { code: 'MAT-03', name: 'Galaxy desk mat', available: 24, minimum: 10 },
]);

const query = ref('');
const onlyLowStock = ref(false);

const visibleProducts = computed(() => products.value.filter(product => {
  const matchesQuery = product.name.toLowerCase().includes(query.value.toLowerCase())
    || product.code.toLowerCase().includes(query.value.toLowerCase());
  const matchesStock = !onlyLowStock.value || product.available < product.minimum;
  return matchesQuery && matchesStock;
}));

const totalAvailable = computed(() => products.value.reduce(
  (total, product) => total + product.available, 0,
));

function restock(code: string) {
  const product = products.value.find(item => item.code === code);
  if (product) product.available += 5;
}

function stockLabel(product: Product) {
  return product.available < product.minimum ? 'Low stock' : 'Available';
}
</script>

<template>
  <section aria-label="Inventory">
    <h1>Orbital inventory</h1>
    <label>Search products <input v-model="query" /></label>
    <label><input v-model="onlyLowStock" type="checkbox" /> Low stock only</label>

    <p>Total available: {{ totalAvailable }}</p>
    <ul>
      <li v-for="product in visibleProducts" :key="product.code">
        <strong>{{ product.name }}</strong>
        <span>{{ product.available }} units — {{ stockLabel(product) }}</span>
        <button @click="restock(product.code)">Add five units</button>
      </li>
    </ul>

    <p v-if="!visibleProducts.length">No products found.</p>
  </section>
</template>
