import axios from 'axios';

const api = axios.create({
    baseURL: '/api',
});

export interface Transaction {
    id: number;
    date: string;
    amount: number;
    comment: string | null;
    expenseItemId: number;
    expenseItemName: string;
}

export interface TransactionUpsert {
    date: string;
    amount: number;
    comment?: string | null;
    expenseItemId: number;
}

export interface DailySummary {
    date: string;
    total: number;
    sticker: 'green' | 'yellow' | 'red';
}

export const transactionsApi = {
    getAll: async (date?: string, year?: number, month?: number) => {
        const params: any = {};
        if (date) params.date = date;
        if (year !== undefined) params.year = year;
        if (month !== undefined) params.month = month;
        const { data } = await api.get<Transaction[]>('/transactions', { params });
        return data;
    },

    getById: async (id: number) => {
        const { data } = await api.get<Transaction>(`/transactions/${id}`);
        return data;
    },

    create: async (dto: TransactionUpsert) => {
        const { data } = await api.post<Transaction>('/transactions', dto);
        return data;
    },

    update: async (id: number, dto: TransactionUpsert) => {
        const { data } = await api.put<Transaction>(`/transactions/${id}`, dto);
        return data;
    },

    delete: async (id: number) => {
        await api.delete(`/transactions/${id}`);
    },

    getDailySummary: async (date: string) => {
        const { data } = await api.get<DailySummary>('/transactions/daily-summary', {
            params: { date },
        });
        return data;
    },
};