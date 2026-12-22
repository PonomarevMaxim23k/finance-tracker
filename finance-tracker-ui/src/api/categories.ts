import axios from 'axios';

const api = axios.create({
    baseURL: '/api',
});

export interface Category {
    id: number;
    name: string;
    monthlyBudget: number;
    isActive: boolean;
}

export interface CategoryUpsert {
    name: string;
    monthlyBudget: number;
    isActive: boolean;
}

export const categoriesApi = {
    getAll: async (isActive?: boolean) => {
        const params = isActive !== undefined ? { isActive } : {};
        const { data } = await api.get<Category[]>('/categories', { params });
        return data;
    },

    getById: async (id: number) => {
        const { data } = await api.get<Category>(`/categories/${id}`);
        return data;
    },

    create: async (dto: CategoryUpsert) => {
        const { data } = await api.post<Category>('/categories', dto);
        return data;
    },

    update: async (id: number, dto: CategoryUpsert) => {
        const { data } = await api.put<Category>(`/categories/${id}`, dto);
        return data;
    },

    delete: async (id: number) => {
        await api.delete(`/categories/${id}`);
    },
};