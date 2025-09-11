// src/pages/OrderReview.tsx
import { useEffect, useState } from "react";
import { ordersApi, ApiError, type Order } from "../api";

export default function OrderReview() {
  const [orders, setOrders] = useState<Order[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  const calculateTotal = (order: Order) => {
    return order.lines.reduce((total, line) => 
      total + (line.unitPrice.amount * line.quantity), 0
    );
  };

  useEffect(() => {
    const fetchOrders = async () => {
      try {
        const submittedOrders = await ordersApi.getSubmitted();
        setOrders(submittedOrders);
      } catch (err: unknown) {
        if (err instanceof ApiError) {
          setError(`API Error: ${err.message}`);
        } else if (err instanceof Error) {
          setError(err.message);
        } else {
          setError("Unknown error occurred.");
        }
      } finally {
        setLoading(false);
      }
    };

    fetchOrders();
  }, []);

  const handleApprove = async (order: Order) => {
    try {
      const total = calculateTotal(order);
      
      await ordersApi.approve({
        orderId: order.id,
        approvedBy: "Admin User", // In real app, get from auth context
        expectedTotal: total
      });
      
      // Remove approved order from list
      setOrders(orders.filter(o => o.id !== order.id));
      alert(`Order ${order.id} approved successfully!`);
    } catch (err) {
      console.error("Approval failed:", err);
      if (err instanceof ApiError) {
        alert(`Failed to approve order: ${err.message}`);
      } else {
        alert("Failed to approve order. Please try again.");
      }
    }
  };

  if (loading) return <p>Loading orders...</p>;
  if (error) return <p className="text-red-500">Error: {error}</p>;
  if (orders.length === 0) return <p>No orders ready for review.</p>;

  return (
    <div className="space-y-6">
      {/* Page Header */}
      <div className="bg-white rounded-lg shadow p-6">
        <h2 className="text-3xl font-bold text-gray-900 mb-2">Order Review</h2>
        <p className="text-gray-600">Review and approve submitted orders</p>
      </div>

      {/* Orders List */}
      {orders.length === 0 ? (
        <div className="bg-white rounded-lg shadow p-8 text-center">
          <div className="text-gray-400 mb-4">
            <svg className="mx-auto h-12 w-12" fill="none" viewBox="0 0 24 24" stroke="currentColor">
              <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M9 12h6m-6 4h6m2 5H7a2 2 0 01-2-2V5a2 2 0 012-2h5.586a1 1 0 01.707.293l5.414 5.414a1 1 0 01.293.707V19a2 2 0 01-2 2z" />
            </svg>
          </div>
          <h3 className="text-lg font-medium text-gray-900 mb-2">No orders for review</h3>
          <p className="text-gray-500">Orders will appear here when they are submitted for approval.</p>
        </div>
      ) : (
        <div className="space-y-4">
          {orders.map((order) => {
            const total = calculateTotal(order);
            const currency = order.lines[0]?.unitPrice.currency || 'NZD';
            
            return (
              <div
                key={order.id}
                className="bg-white rounded-lg shadow-md p-6 border border-gray-200 hover:shadow-lg transition-shadow"
              >
                <div className="flex justify-between items-start">
                  <div className="flex-1">
                    {/* Order Header */}
                    <div className="flex items-center mb-3">
                      <div className="flex-shrink-0 w-10 h-10 bg-orange-100 rounded-full flex items-center justify-center">
                        <svg className="w-5 h-5 text-orange-600" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                          <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M9 12h6m-6 4h6m2 5H7a2 2 0 01-2-2V5a2 2 0 012-2h5.586a1 1 0 01.707.293l5.414 5.414a1 1 0 01.293.707V19a2 2 0 01-2 2z" />
                        </svg>
                      </div>
                      <div className="ml-4">
                        <h3 className="text-lg font-semibold text-gray-900">
                          Order #{order.id.slice(0, 8)}...
                        </h3>
                        <p className="text-sm text-gray-600">
                          Submitted on {new Date(order.createdAt).toLocaleDateString()} at {new Date(order.createdAt).toLocaleTimeString()}
                        </p>
                      </div>
                    </div>

                    {/* Order Details */}
                    <div className="grid grid-cols-1 md:grid-cols-2 gap-4 mb-4">
                      <div>
                        <p className="text-sm font-medium text-gray-700 mb-1">Submitted by</p>
                        <p className="text-sm text-gray-900">{order.submittedBy}</p>
                      </div>
                      <div>
                        <p className="text-sm font-medium text-gray-700 mb-1">Total Amount</p>
                        <p className="text-lg font-semibold text-gray-900">
                          {total.toFixed(2)} {currency}
                        </p>
                      </div>
                    </div>

                    {/* Order Items */}
                    <div className="border-t border-gray-200 pt-4">
                      <p className="text-sm font-medium text-gray-700 mb-3">Order Items</p>
                      <div className="space-y-2">
                        {order.lines.map((line, index) => (
                          <div key={index} className="flex justify-between items-center py-2 px-3 bg-gray-50 rounded-md">
                            <div className="flex-1">
                              <p className="text-sm font-medium text-gray-900">
                                Product ID: {line.productId.slice(0, 8)}...
                              </p>
                              <p className="text-sm text-gray-600">
                                Quantity: {line.quantity} × {line.unitPrice.amount} {line.unitPrice.currency}
                              </p>
                            </div>
                            <div className="text-right">
                              <p className="text-sm font-medium text-gray-900">
                                {(line.quantity * line.unitPrice.amount).toFixed(2)} {line.unitPrice.currency}
                              </p>
                            </div>
                          </div>
                        ))}
                      </div>
                    </div>
                  </div>

                  {/* Approve Button */}
                  <div className="ml-6 flex-shrink-0">
                    <button 
                      onClick={() => handleApprove(order)}
                      className="inline-flex items-center px-6 py-3 border border-transparent text-sm font-medium rounded-md shadow-sm text-white bg-green-600 hover:bg-green-700 focus:outline-none focus:ring-2 focus:ring-offset-2 focus:ring-green-500 transition-colors"
                    >
                      <svg className="w-4 h-4 mr-2" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                        <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M5 13l4 4L19 7" />
                      </svg>
                      Approve Order
                    </button>
                  </div>
                </div>
              </div>
            );
          })}
        </div>
      )}
    </div>
  );
}