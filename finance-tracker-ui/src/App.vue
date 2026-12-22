<script setup lang="ts">
import { RouterLink, RouterView } from 'vue-router';
</script>

<template>
    <div class="app">
        <nav>
            <RouterLink to="/categories">Категории</RouterLink>
            <RouterLink to="/expense-items">Статьи расходов</RouterLink>
            <RouterLink to="/transactions">Транзакции</RouterLink>
        </nav>
        <main>
            <RouterView />
        </main>
    </div>
</template>

<style>
    body {
        font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', sans-serif;
        margin: 0;
        padding: 0;
    }

    .app {
        max-width: 1200px;
        margin: 0 auto;
        padding: 20px;
    }

    nav {
        display: flex;
        gap: 20px;
        margin-bottom: 30px;
        padding-bottom: 20px;
        border-bottom: 2px solid #e0e0e0;
    }

        nav a {
            text-decoration: none;
            color: #333;
            font-weight: 500;
            padding: 8px 16px;
            border-radius: 4px;
            transition: background 0.2s;
        }

            nav a:hover {
                background: #f0f0f0;
            }

            nav a.router-link-active {
                background: #007bff;
                color: white;
            }

    button {
        padding: 8px 16px;
        border: none;
        border-radius: 4px;
        cursor: pointer;
        font-size: 14px;
        transition: opacity 0.2s;
    }

        button:hover {
            opacity: 0.8;
        }

        button.primary {
            background: #007bff;
            color: white;
        }

        button.danger {
            background: #dc3545;
            color: white;
        }

        button.secondary {
            background: #6c757d;
            color: white;
        }

    input, select {
        padding: 8px;
        border: 1px solid #ccc;
        border-radius: 4px;
        font-size: 14px;
    }

    table {
        width: 100%;
        border-collapse: collapse;
        margin-top: 20px;
    }

    th, td {
        padding: 12px;
        text-align: left;
        border-bottom: 1px solid #e0e0e0;
    }

    th {
        background: #f8f9fa;
        font-weight: 600;
    }

    .error {
        color: #dc3545;
        margin-top: 10px;
        padding: 10px;
        background: #f8d7da;
        border-radius: 4px;
    }

    .success {
        color: #155724;
        margin-top: 10px;
        padding: 10px;
        background: #d4edda;
        border-radius: 4px;
    }
</style>