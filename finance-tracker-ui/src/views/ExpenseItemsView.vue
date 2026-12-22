<script setup lang="ts">
import { ref, onMounted } from 'vue';
import { expenseItemsApi } from '../api/expenseItems';
import type { ExpenseItem, ExpenseItemUpsert } from '../api/expenseItems';
import { categoriesApi } from '../api/categories';
import type { Category } from '../api/categories';

const items = ref<ExpenseItem[]>([]);
const categories = ref<Category[]>([]);
const loading = ref(false);
const error = ref('');
const success = ref('');

const showForm = ref(false);
const editingId = ref<number | null>(null);
const form = ref<ExpenseItemUpsert>({
  name: '',
  categoryId: 0,
  isActive: true,
});

const loadData = async () => {
  loading.value = true;
  error.value = '';
  try {
    const [itemsData, catsData] = await Promise.all([
      expenseItemsApi.getAll(),
      categoriesApi.getAll(),
    ]);
    items.value = itemsData;
    categories.value = catsData;
  } catch (e: any) {
    error.value = e.response?.data?.message || 'Ошибка загрузки';
  } finally {
    loading.value = false;
  }
};

const openCreate = () => {
  editingId.value = null;
  form.value = { name: '', categoryId: categories.value[0]?.id || 0, isActive: true };
  showForm.value = true;
};

const openEdit = (item: ExpenseItem) => {
  editingId.value = item.id;
  form.value = {
    name: item.name,
    categoryId: item.categoryId,
    isActive: item.isActive,
  };
  showForm.value = true;
};

const save = async () => {
  error.value = '';
  success.value = '';
  try {
    if (editingId.value) {
      await expenseItemsApi.update(editingId.value, form.value);
      success.value = 'Статья обновлена';
    } else {
      await expenseItemsApi.create(form.value);
      success.value = 'Статья создана';
    }
    showForm.value = false;
    await loadData();
  } catch (e: any) {
    error.value = e.response?.data?.message || 'Ошибка сохранения';
  }
};

const remove = async (id: number) => {
  if (!confirm('Удалить статью?')) return;
  error.value = '';
  try {
    await expenseItemsApi.delete(id);
    await loadData();
  } catch (e: any) {
    error.value = e.response?.data?.message || 'Ошибка удаления';
  }
};

onMounted(loadData);
</script>

<template>
    <div>
        <h1>Статьи расходов</h1>
        <button class="primary" @click="openCreate">+ Добавить статью</button>

        <div v-if="showForm" class="form">
            <h3>{{ editingId ? 'Редактировать' : 'Создать' }} статью</h3>
            <div>
                <label>Название:</label>
                <input v-model="form.name" type="text" />
            </div>
            <div>
                <label>Категория:</label>
                <select v-model.number="form.categoryId">
                    <option v-for="cat in categories" :key="cat.id" :value="cat.id">
                        {{ cat.name }}
                    </option>
                </select>
            </div>
            <div>
                <label>
                    <input v-model="form.isActive" type="checkbox" />
                    Активная
                </label>
            </div>
            <div class="form-actions">
                <button class="primary" @click="save">Сохранить</button>
                <button class="secondary" @click="showForm = false">Отмена</button>
            </div>
        </div>

        <div v-if="error" class="error">{{ error }}</div>
        <div v-if="success" class="success">{{ success }}</div>

        <div v-if="loading">Загрузка...</div>
        <table v-else>
            <thead>
                <tr>
                    <th>ID</th>
                    <th>Название</th>
                    <th>Категория</th>
                    <th>Активная</th>
                    <th>Действия</th>
                </tr>
            </thead>
            <tbody>
                <tr v-for="item in items" :key="item.id">
                    <td>{{ item.id }}</td>
                    <td>{{ item.name }}</td>
                    <td>{{ item.categoryName }}</td>
                    <td>{{ item.isActive ? 'Да' : 'Нет' }}</td>
                    <td>
                        <button class="secondary" @click="openEdit(item)">Изменить</button>
                        <button class="danger" @click="remove(item.id)">Удалить</button>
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
        .form select {
            width: 300px;
        }

    .form-actions {
        margin-top: 20px;
        display: flex;
        gap: 10px;
    }
</style>