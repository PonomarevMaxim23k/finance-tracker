import axios from 'axios';

const api = axios.create({
    baseURL: '/api',
});

export interface ExpenseItem {
    id: number;
    name: string;
    categoryId: number;
    categoryName: string;
    isActive: boolean;
}

export interface ExpenseItemUpsert {
    name: string;
    categoryId: number;
    isActive: boolean;
}

export const expenseItemsApi = {
    getAll: async (categoryId?: number, isActive?: boolean) => {
        const params: any = {};
        if (categoryId !== undefined) params.categoryId = categoryId;
        if (isActive !== undefined) params.isActive = isActive;
        const { data } = await api.get<ExpenseItem[]>('/expense-items', { params });
        return data;
    },

    getById: async (id: number) => {
        const { data } = await api.get<ExpenseItem>(`/expense-items/${id}`);
        return data;
    },

    create: async (dto: ExpenseItemUpsert) => {
        const { data } = await api.post<ExpenseItem>('/expense-items', dto);
        return data;
    },

    update: async (id: number, dto: ExpenseItemUpsert) => {
        const { data } = await api.put<ExpenseItem>(`/expense-items/${id}`, dto);
        return data;
    },

    delete: async (id: number) => {
        await api.delete(`/expense-items/${id}`);
    },
};