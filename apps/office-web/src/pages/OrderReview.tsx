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
    <div>
      <h2 className="text-xl font-bold mb-4">Submitted Orders</h2>
      <ul className="space-y-4">
        {orders.map((order) => {
          const total = calculateTotal(order);
          const currency = order.lines[0]?.unitPrice.currency || 'NZD';
          
          return (
            <li
              key={order.id}
              className="p-4 bg-white rounded shadow"
            >
              <div className="flex justify-between items-start">
                <div className="flex-1">
                  <p className="font-medium">Order ID: {order.id}</p>
                  <p className="text-sm text-gray-600">
                    Date: {new Date(order.createdAt).toLocaleString()}
                  </p>
                  <p className="text-sm text-gray-600">
                    Submitted by: {order.submittedBy}
                  </p>
                  <div className="mt-2">
                    <p className="text-sm font-medium">Items:</p>
                    <ul className="text-sm text-gray-600">
                      {order.lines.map((line, index) => (
                        <li key={index}>
                          {line.quantity}x Product ({line.productId.slice(0, 8)}...) 
                          @ {line.unitPrice.amount} {line.unitPrice.currency}
                        </li>
                      ))}
                    </ul>
                  </div>
                  <p className="text-sm font-semibold mt-2">
                    Total: {total.toFixed(2)} {currency}
                  </p>
                </div>
                <button 
                  onClick={() => handleApprove(order)}
                  className="bg-blue-600 text-white px-4 py-2 rounded hover:bg-blue-700 ml-4"
                >
                  Approve
                </button>
              </div>
            </li>
          );
        })}
      </ul>
    </div>
  );
}