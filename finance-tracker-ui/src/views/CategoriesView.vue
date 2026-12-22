<script setup lang="ts">
import { ref, onMounted } from 'vue';
import { categoriesApi } from '../api/categories';
import type { Category, CategoryUpsert } from '../api/categories';

const categories = ref<Category[]>([]);
const loading = ref(false);
const error = ref('');
const success = ref('');

const showForm = ref(false);
const editingId = ref<number | null>(null);
const form = ref<CategoryUpsert>({
  name: '',
  monthlyBudget: 0,
  isActive: true,
});

const loadCategories = async () => {
  loading.value = true;
  error.value = '';
  try {
    categories.value = await categoriesApi.getAll();
  } catch (e: any) {
    error.value = e.response?.data?.message || 'Ошибка загрузки';
  } finally {
    loading.value = false;
  }
};

const openCreate = () => {
  editingId.value = null;
  form.value = { name: '', monthlyBudget: 0, isActive: true };
  showForm.value = true;
};

const openEdit = (cat: Category) => {
  editingId.value = cat.id;
  form.value = {
    name: cat.name,
    monthlyBudget: cat.monthlyBudget,
    isActive: cat.isActive,
  };
  showForm.value = true;
};

const save = async () => {
  error.value = '';
  success.value = '';
  try {
    if (editingId.value) {
      await categoriesApi.update(editingId.value, form.value);
      success.value = 'Категория обновлена';
    } else {
      await categoriesApi.create(form.value);
      success.value = 'Категория создана';
    }
    showForm.value = false;
    await loadCategories();
  } catch (e: any) {
    error.value = e.response?.data?.message || 'Ошибка сохранения';
  }
};

const remove = async (id: number) => {
  if (!confirm('Удалить категорию?')) return;
  error.value = '';
  try {
    await categoriesApi.delete(id);
    await loadCategories();
  } catch (e: any) {
    error.value = e.response?.data?.message || 'Ошибка удаления';
  }
};

onMounted(loadCategories);
</script>

<template>
    <div>
        <h1>Категории расходов</h1>
        <button class="primary" @click="openCreate">+ Добавить категорию</button>

        <div v-if="showForm" class="form">
            <h3>{{ editingId ? 'Редактировать' : 'Создать' }} категорию</h3>
            <div>
                <label>Название:</label>
                <input v-model="form.name" type="text" />
            </div>
            <div>
                <label>Месячный бюджет (₽):</label>
                <input v-model.number="form.monthlyBudget" type="number" min="0" />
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
                    <th>Бюджет</th>
                    <th>Активная</th>
                    <th>Действия</th>
                </tr>
            </thead>
            <tbody>
                <tr v-for="cat in categories" :key="cat.id">
                    <td>{{ cat.id }}</td>
                    <td>{{ cat.name }}</td>
                    <td>{{ cat.monthlyBudget.toFixed(2) }} ₽</td>
                    <td>{{ cat.isActive ? 'Да' : 'Нет' }}</td>
                    <td>
                        <button class="secondary" @click="openEdit(cat)">Изменить</button>
                        <button class="danger" @click="remove(cat.id)">Удалить</button>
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
        .form input[type="number"] {
            width: 300px;
        }

    .form-actions {
        margin-top: 20px;
        display: flex;
        gap: 10px;
    }
</style>