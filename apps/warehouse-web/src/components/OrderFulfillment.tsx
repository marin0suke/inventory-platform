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

interface ShippingState {
  shippingOrderId: string | null;
  isShipping: boolean;
  shippedBy: string;
  showShipModal: boolean;
  error: string | null;
}

export default function OrderFulfillment() {
  const [state, setState] = useState<OrderFulfillmentState>({
    orders: [],
    loading: true,
    error: null,
  });

  const [shippingState, setShippingState] = useState<ShippingState>({
    shippingOrderId: null,
    isShipping: false,
    shippedBy: '',
    showShipModal: false,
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

  const handleShipOrderClick = (orderId: string) => {
    setShippingState({
      shippingOrderId: orderId,
      isShipping: false,
      shippedBy: '',
      showShipModal: true,
      error: null,
    });
  };

  const handleShipOrderConfirm = async () => {
    if (!shippingState.shippedBy.trim()) {
      setShippingState(prev => ({ ...prev, error: 'Shipper name is required' }));
      return;
    }

    if (!shippingState.shippingOrderId) return;

    setShippingState(prev => ({ ...prev, isShipping: true, error: null }));

    try {
      await warehouseApi.shipOrder(shippingState.shippingOrderId, shippingState.shippedBy.trim());

      // Remove shipped order from the list
      setState(prev => ({
        ...prev,
        orders: prev.orders.filter(order => order.id !== shippingState.shippingOrderId)
      }));

      // Close modal and reset shipping state
      setShippingState({
        shippingOrderId: null,
        isShipping: false,
        shippedBy: '',
        showShipModal: false,
        error: null,
      });

      // Show success feedback (could be enhanced with a toast notification)
      alert('Order shipped successfully!');
    } catch (error) {
      const errorMessage = error instanceof ApiError
        ? `Failed to ship order: ${error.message}`
        : `Network error: ${error}`;

      setShippingState(prev => ({
        ...prev,
        error: errorMessage,
        isShipping: false
      }));
    }
  };

  const handleShipOrderCancel = () => {
    setShippingState({
      shippingOrderId: null,
      isShipping: false,
      shippedBy: '',
      showShipModal: false,
      error: null,
    });
  };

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
                    className="bg-blue-500 hover:bg-blue-700 text-white font-bold py-1 px-3 rounded text-sm disabled:bg-gray-400"
                    onClick={() => handleShipOrderClick(order.id)}
                    disabled={shippingState.isShipping}
                  >
                    Ship Order
                  </button>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>

      {/* Ship Order Modal */}
      {shippingState.showShipModal && (
        <div className="fixed inset-0 bg-gray-600 bg-opacity-50 overflow-y-auto h-full w-full z-50">
          <div className="relative top-20 mx-auto p-5 border w-96 shadow-lg rounded-md bg-white">
            <div className="mt-3 text-center">
              <h3 className="text-lg font-medium text-gray-900 mb-4">
                Ship Order
              </h3>
              <p className="text-sm text-gray-500 mb-4">
                Order ID: {shippingState.shippingOrderId?.substring(0, 8)}...
              </p>

              <div className="mb-4">
                <label htmlFor="shippedBy" className="block text-sm font-medium text-gray-700 mb-2">
                  Shipped by (your name):
                </label>
                <input
                  type="text"
                  id="shippedBy"
                  value={shippingState.shippedBy}
                  onChange={(e) => setShippingState(prev => ({
                    ...prev,
                    shippedBy: e.target.value,
                    error: null
                  }))}
                  className="w-full px-3 py-2 border border-gray-300 rounded-md focus:outline-none focus:ring-blue-500 focus:border-blue-500"
                  placeholder="Enter your name"
                  disabled={shippingState.isShipping}
                />
              </div>

              {shippingState.error && (
                <div className="mb-4 p-2 bg-red-100 border border-red-400 text-red-700 rounded">
                  {shippingState.error}
                </div>
              )}

              <div className="flex justify-center space-x-4">
                <button
                  onClick={handleShipOrderCancel}
                  disabled={shippingState.isShipping}
                  className="bg-gray-300 hover:bg-gray-400 text-gray-800 font-bold py-2 px-4 rounded disabled:bg-gray-200"
                >
                  Cancel
                </button>
                <button
                  onClick={handleShipOrderConfirm}
                  disabled={shippingState.isShipping || !shippingState.shippedBy.trim()}
                  className="bg-blue-500 hover:bg-blue-700 text-white font-bold py-2 px-4 rounded disabled:bg-gray-400"
                >
                  {shippingState.isShipping ? 'Shipping...' : 'Ship Order'}
                </button>
              </div>
            </div>
          </div>
        </div>
      )}
    </div>
  );
}