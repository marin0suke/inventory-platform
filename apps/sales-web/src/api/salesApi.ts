import { api } from './baseApi';

export type Product = { // should match ProductDto
    id: string,
    name: string,
    description: string,
    price: number,
}

export const salesApi = {
    getProducts: (): Promise<Product[]> => {
        return api.get<Product[]>('/products');
    },
};