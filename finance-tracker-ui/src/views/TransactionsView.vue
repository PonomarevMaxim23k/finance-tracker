<script setup lang="ts">
import { ref, onMounted, watch } from 'vue';
import { transactionsApi } from '../api/transactions';
import type { Transaction, TransactionUpsert, DailySummary } from '../api/transactions';
import { expenseItemsApi } from '../api/expenseItems';
import type { ExpenseItem } from '../api/expenseItems';

const transactions = ref<Transaction[]>([]);
const activeItems = ref<ExpenseItem[]>([]);
const loading = ref(false);
const error = ref('');
const success = ref('');

// Фильтры
const filterType = ref<'all' | 'day' | 'month'>('all');
const selectedDate = ref(new Date().toISOString().slice(0, 10));
const selectedYear = ref(new Date().getFullYear());
const selectedMonth = ref(new Date().getMonth() + 1);

// Daily summary
const dailySummary = ref<DailySummary | null>(null);

// Форма
const showForm = ref(false);
const editingId = ref<number | null>(null);
const form = ref<TransactionUpsert>({
  date: new Date().toISOString().slice(0, 10),
  amount: 0,
  comment: '',
  expenseItemId: 0,
});

const loadTransactions = async () => {
  loading.value = true;
  error.value = '';
  try {
    let data: Transaction[];
    if (filterType.value === 'day') {
      data = await transactionsApi.getAll(selectedDate.value);
      dailySummary.value = await transactionsApi.getDailySummary(selectedDate.value);
    } else if (filterType.value === 'month') {
      data = await transactionsApi.getAll(undefined, selectedYear.value, selectedMonth.value);
      dailySummary.value = null;
    } else {
      data = await transactionsApi.getAll();
      dailySummary.value = null;
    }
    transactions.value = data;
  } catch (e: any) {
    error.value = e.response?.data?.message || 'Ошибка загрузки';
  } finally {
    loading.value = false;
  }
};

const loadActiveItems = async () => {
  try {
    activeItems.value = await expenseItemsApi.getAll(undefined, true);
  } catch (e: any) {
    error.value = e.response?.data?.message || 'Ошибка загрузки статей';
  }
};

const openCreate = () => {
  editingId.value = null;
  form.value = {
    date: new Date().toISOString().slice(0, 10),
    amount: 0,
    comment: '',
    expenseItemId: activeItems.value[0]?.id || 0,
  };
  showForm.value = true;
};

const openEdit = (tx: Transaction) => {
  editingId.value = tx.id;
  form.value = {
    date: tx.date,
    amount: tx.amount,
    comment: tx.comment || '',
    expenseItemId: tx.expenseItemId,
  };
  showForm.value = true;
};

const save = async () => {
  error.value = '';
  success.value = '';
  try {
    if (editingId.value) {
      await transactionsApi.update(editingId.value, form.value);
      success.value = 'Транзакция обновлена';
    } else {
      await transactionsApi.create(form.value);
      success.value = 'Транзакция создана';
    }
    showForm.value = false;
    await loadTransactions();
  } catch (e: any) {
    error.value = e.response?.data?.message || 'Ошибка сохранения';
  }
};

const remove = async (id: number) => {
  if (!confirm('Удалить транзакцию?')) return;
  error.value = '';
  try {
    await transactionsApi.delete(id);
    await loadTransactions();
  } catch (e: any) {
    error.value = e.response?.data?.message || 'Ошибка удаления';
  }
};

const getStickerColor = (sticker: string) => {
  if (sticker === 'green') return '#28a745';
  if (sticker === 'yellow') return '#ffc107';
  return '#dc3545';
};

const getStickerText = (sticker: string) => {
  if (sticker === 'green') return 'Экономно';
  if (sticker === 'yellow') return 'В пределах обычного';
  return 'Затратно';
};

watch([filterType, selectedDate, selectedYear, selectedMonth], loadTransactions);

onMounted(async () => {
  await loadActiveItems();
  await loadTransactions();
});
</script>

<template>
    <div>
        <h1>Транзакции</h1>
        <button class="primary" @click="openCreate">+ Добавить транзакцию</button>

        <div v-if="showForm" class="form">
            <h3>{{ editingId ? 'Редактировать' : 'Создать' }} транзакцию</h3>
            <div>
                <label>Дата:</label>
                <input v-model="form.date" type="date" />
            </div>
            <div>
                <label>Сумма (₽):</label>
                <input v-model.number="form.amount" type="number" min="0.01" step="0.01" />
            </div>
            <div>
                <label>Статья расхода:</label>
                <select v-model.number="form.expenseItemId">
                    <option v-for="item in activeItems" :key="item.id" :value="item.id">
                        {{ item.name }} ({{ item.categoryName }})
                    </option>
                </select>
            </div>
            <div>
                <label>Комментарий:</label>
                <input v-model="form.comment" type="text" />
            </div>
            <div class="form-actions">
                <button class="primary" @click="save">Сохранить</button>
                <button class="secondary" @click="showForm = false">Отмена</button>
            </div>
        </div>

        <div v-if="error" class="error">{{ error }}</div>
        <div v-if="success" class="success">{{ success }}</div>

        <div class="filters">
            <label>
                <input v-model="filterType" type="radio" value="all" />
                Все
            </label>
            <label>
                <input v-model="filterType" type="radio" value="day" />
                За день:
                <input v-model="selectedDate" type="date" :disabled="filterType !== 'day'" />
            </label>
            <label>
                <input v-model="filterType" type="radio" value="month" />
                За месяц:
                <select v-model.number="selectedYear" :disabled="filterType !== 'month'">
                    <option v-for="y in [2024, 2025, 2026, 2027]" :key="y" :value="y">{{ y }}</option>
                </select>
                <select v-model.number="selectedMonth" :disabled="filterType !== 'month'">
                    <option v-for="m in 12" :key="m" :value="m">{{ m }}</option>
                </select>
            </label>
        </div>

        <div v-if="dailySummary" class="daily-summary">
            <div class="sticker" :style="{ backgroundColor: getStickerColor(dailySummary.sticker) }">
                {{ getStickerText(dailySummary.sticker) }}
            </div>
            <div class="total">
                Итого за {{ dailySummary.date }}: {{ dailySummary.total.toFixed(2) }} ₽
            </div>
        </div>

        <div v-if="loading">Загрузка...</div>
        <table v-else>
            <thead>
                <tr>
                    <th>ID</th>
                    <th>Дата</th>
                    <th>Сумма</th>
                    <th>Статья</th>
                    <th>Комментарий</th>
                    <th>Действия</th>
                </tr>
            </thead>
            <tbody>
                <tr v-for="tx in transactions" :key="tx.id">
                    <td>{{ tx.id }}</td>
                    <td>{{ tx.date }}</td>
                    <td>{{ tx.amount.toFixed(2) }} ₽</td>
                    <td>{{ tx.expenseItemName }}</td>
                    <td>{{ tx.comment || '—' }}</td>
                    <td>
                        <button class="secondary" @click="openEdit(tx)">Изменить</button>
                        <button class="danger" @click="remove(tx.id)">Удалить</button>
                    </td>
                </tr>
            </tbody>
        </table>
    </div>
</template>

<style scoped>
    .form {
        margin: 20px 0;
        padding: 20px;
        background: #f8f9fa;
        border-radius: 8px;
    }

        .form > div {
            margin-bottom: 10px;
        }

        .form label {
            display: inline-block;
            width: 180px;
        }

        .form input[type="text"],
        .form input[type="number"],
        .form input[type="date"],
        .form select {
            width: 300px;
        }

    .form-actions {
        margin-top: 20px;
        display: flex;
        gap: 10px;
    }

    .filters {
        margin: 20px 0;
        padding: 15px;
        background: #f8f9fa;
        border-radius: 8px;
        display: flex;
        gap: 20px;
        flex-wrap: wrap;
    }

        .filters label {
            display: flex;
            align-items: center;
            gap: 5px;
        }

    .daily-summary {
        margin: 20px 0;
        padding: 20px;
        background: #f8f9fa;
        border-radius: 8px;
        display: flex;
        align-items: center;
        gap: 20px;
    }

    .sticker {
        padding: 10px 20px;
        border-radius: 20px;
        color: white;
        font-weight: 600;
    }

    .total {
        font-size: 18px;
        font-weight: 500;
    }
</style>