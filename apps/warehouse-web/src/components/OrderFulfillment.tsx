import { useState, useEffect } from 'react';
import { warehouseApi } from '../api';
import type { WarehouseOrder } from '../types/warehouse';
import { OrderStatus } from '../types/warehouse';
import { ApiError } from '../api/baseApi';

interface OrderFulfillmentState {
  orders: WarehouseOrder[];
  loading: boolean;
  error: string | null;
}

export default function OrderFulfillment() {
  const [state, setState] = useState<OrderFulfillmentState>({
    orders: [],
    loading: true,
    error: null,
  });

  useEffect(() => {
    const fetchOrders = async () => {
      try {
        setState(prev => ({ ...prev, loading: true, error: null }));
        const orders = await warehouseApi.getApprovedOrders();
        setState(prev => ({ ...prev, orders, loading: false }));
      } catch (error) {
        const errorMessage = error instanceof ApiError
          ? `API Error: ${error.message}`
          : `Network Error: ${error}`;
        setState(prev => ({ ...prev, error: errorMessage, loading: false }));
      }
    };

    fetchOrders();
  }, []);

  const formatDate = (dateString: string) => {
    return new Date(dateString).toLocaleDateString('en-NZ', {
      year: 'numeric',
      month: 'short',
      day: 'numeric',
      hour: '2-digit',
      minute: '2-digit',
    });
  };

  const formatCurrency = (amount: number, currency: string) => {
    return new Intl.NumberFormat('en-NZ', {
      style: 'currency',
      currency: currency,
    }).format(amount);
  };

  const getStatusBadge = (status: OrderStatus) => {
    const baseClasses = "px-2 py-1 text-xs font-semibold rounded-full";
    switch (status) {
      case OrderStatus.Approved:
        return `${baseClasses} bg-green-100 text-green-800`;
      case OrderStatus.Shipped:
        return `${baseClasses} bg-blue-100 text-blue-800`;
      default:
        return `${baseClasses} bg-gray-100 text-gray-800`;
    }
  };

  if (state.loading) {
    return (
      <div className="bg-white shadow rounded-lg p-6">
        <div className="animate-pulse">
          <div className="h-4 bg-gray-200 rounded w-1/4 mb-4"></div>
          <div className="space-y-3">
            {[...Array(3)].map((_, i) => (
              <div key={i} className="h-16 bg-gray-200 rounded"></div>
            ))}
          </div>
        </div>
      </div>
    );
  }

  if (state.error) {
    return (
      <div className="bg-white shadow rounded-lg p-6">
        <div className="text-center">
          <div className="text-red-500 text-lg font-semibold mb-2">
            Failed to Load Orders
          </div>
          <p className="text-gray-600 mb-4">{state.error}</p>
          <button
            onClick={() => window.location.reload()}
            className="bg-blue-500 hover:bg-blue-700 text-white font-bold py-2 px-4 rounded"
          >
            Retry
          </button>
        </div>
      </div>
    );
  }

  if (state.orders.length === 0) {
    return (
      <div className="bg-white shadow rounded-lg p-6">
        <div className="text-center">
          <div className="text-gray-500 text-lg font-semibold mb-2">
            No Approved Orders
          </div>
          <p className="text-gray-600">
            There are currently no orders ready for shipment.
          </p>
        </div>
      </div>
    );
  }

  return (
    <div className="bg-white shadow rounded-lg overflow-hidden">
      <div className="px-6 py-4 border-b border-gray-200">
        <h2 className="text-lg font-semibold text-gray-900">
          Orders Ready for Shipment ({state.orders.length})
        </h2>
      </div>

      <div className="overflow-x-auto">
        <table className="min-w-full divide-y divide-gray-200">
          <thead className="bg-gray-50">
            <tr>
              <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">
                Order
              </th>
              <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">
                Created
              </th>
              <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">
                Approved By
              </th>
              <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">
                Items
              </th>
              <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">
                Status
              </th>
              <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">
                Actions
              </th>
            </tr>
          </thead>
          <tbody className="bg-white divide-y divide-gray-200">
            {state.orders.map((order) => (
              <tr key={order.id} className="hover:bg-gray-50">
                <td className="px-6 py-4 whitespace-nowrap">
                  <div className="text-sm font-medium text-gray-900">
                    {order.id.substring(0, 8)}...
                  </div>
                </td>
                <td className="px-6 py-4 whitespace-nowrap">
                  <div className="text-sm text-gray-900">
                    {formatDate(order.createdAt)}
                  </div>
                </td>
                <td className="px-6 py-4 whitespace-nowrap">
                  <div className="text-sm text-gray-900">
                    {order.approvedBy || 'Unknown'}
                  </div>
                </td>
                <td className="px-6 py-4">
                  <div className="text-sm text-gray-900">
                    {order.lines.map((line, index) => (
                      <div key={index} className="mb-1 last:mb-0">
                        <span className="font-medium">{line.quantity}x</span>
                        <span className="text-gray-600 ml-1">
                          Product {line.productId.substring(0, 8)}...
                        </span>
                        <span className="text-gray-500 ml-1">
                          @ {formatCurrency(line.unitPriceAmount, line.unitPriceCurrency)}
                        </span>
                      </div>
                    ))}
                  </div>
                </td>
                <td className="px-6 py-4 whitespace-nowrap">
                  <span className={getStatusBadge(order.status)}>
                    {order.status}
                  </span>
                </td>
                <td className="px-6 py-4 whitespace-nowrap text-sm font-medium">
                  <button
                    className="bg-blue-500 hover:bg-blue-700 text-white font-bold py-1 px-3 rounded text-sm"
                    onClick={() => {
                      // TODO: Implement ship order functionality
                      alert(`Ship order ${order.id.substring(0, 8)}... - Coming in next commit!`);
                    }}
                  >
                    Ship Order
                  </button>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </div>
  );
}