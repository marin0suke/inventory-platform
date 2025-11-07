import { useState, useEffect } from "react";
import { type Product, ApiError, salesApi } from '../api/index';

const ProductsList = () => {
    const [products, setProducts] = useState<Product[]>([]);
    const [loading, setLoading] = useState<boolean>(true); 
    const [error, setError] = useState<Error | null>(null);

    useEffect(() => {
        const fetchProducts = async () => {
            try {
                const data = await salesApi.getProducts();
                setProducts(data);
            } catch (err) {
                if (err instanceof ApiError) {
                    setError(err);
                } else {
                    setError(new Error('An unexpected error occurred'));
                }
            } finally {
                setLoading(false);
            }
        };

        fetchProducts();
    }, []);

    if (loading) return (
        <div className="min-h-screen bg-gray-50 flex items-center justify-center">
            <div className="text-xl text-gray-600">Loading...</div>
        </div>
    );

    if (error) return (
        <div className="min-h-screen bg-gray-50 flex items-center justify-center">
            <div className="bg-red-50 border border-red-200 rounded-lg p-6 max-w-md">
                <h2 className="text-red-800 font-semibold mb-2">Error</h2>
                <p className="text-red-600">
                    {error.message} {error instanceof ApiError && `(Status: ${error.status})`}
                </p>
            </div>
        </div>
    );

    return (
        <div className="min-h-screen bg-gray-50">
            <div className="max-w-6xl mx-auto p-6">
                <h1 className="text-3xl font-bold text-gray-900 mb-8">Products</h1>
                {products.length === 0 ? (
                    <p className="text-gray-500 text-center">No products found</p>
                ) : (
                    <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
                        {products.map(p => (
                            <div
                                key={p.id}
                                className="bg-white border border-gray-200 rounded-lg p-6 shadow-sm hover:shadow-md transition-shadow"
                            >
                                <h2 className="text-xl font-semibold text-gray-900 mb-2">
                                    {p.name}
                                </h2>
                                <p className="text-gray-600 text-sm mb-4">
                                    {p.description}
                                </p>
                                <p className="text-2xl font-bold text-blue-600">
                                    ${p.price.toFixed(2)}
                                </p>
                            </div>
                        ))}
                    </div>
                )}
            </div>
        </div>
    );
};

export default ProductsList;