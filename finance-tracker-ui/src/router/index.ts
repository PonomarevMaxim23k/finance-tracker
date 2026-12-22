import { createRouter, createWebHistory } from 'vue-router';
import CategoriesView from '../views/CategoriesView.vue';
import ExpenseItemsView from '../views/ExpenseItemsView.vue';
import TransactionsView from '../views/TransactionsView.vue';


const router = createRouter({
    history: createWebHistory(),
    routes: [
        { path: '/', redirect: '/categories' },
        { path: '/categories', component: CategoriesView },
        { path: '/expense-items', component: ExpenseItemsView },
        { path: '/transactions', component: TransactionsView },
    ],
});

export default router;