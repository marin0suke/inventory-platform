// src/pages/Dashboard.tsx
import { useEffect, useState } from "react";
import { Link } from "react-router-dom";
import { ordersApi, ApiError, type Order } from "../api";
import CreateOrderForm from "../components/CreateOrderForm";

export default function Dashboard() {
  const [orders, setOrders] = useState<Order[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    const fetchOrders = async () => {
      try {
        const allOrders = await ordersApi.getAll();
        setOrders(allOrders);
      } catch (err) {
        if (err instanceof ApiError) {
          setError(`Failed to load orders: ${err.message}`);
        } else {
          setError("Failed to load orders");
        }
      } finally {
        setLoading(false);
      }
    };

    fetchOrders();
  }, []);

  const getOrderStats = () => {
    if (orders.length === 0) return { total: 0, pending: 0, submitted: 0, approved: 0 };
    
    return {
      total: orders.length,
      pending: orders.filter(o => o.status === 0).length,
      submitted: orders.filter(o => o.status === 1).length,
      approved: orders.filter(o => o.status === 2).length,
    };
  };

  const stats = getOrderStats();
  const recentOrders = orders.slice(0, 5);

  return (
    <div className="space-y-8">
      {/* Page Header */}
      <div className="bg-white rounded-lg shadow p-6">
        <h1 className="text-3xl font-bold text-gray-900 mb-2">Office Dashboard</h1>
        <p className="text-gray-600">Manage orders and track inventory operations</p>
      </div>

      {/* Statistics Cards */}
      <div className="grid grid-cols-1 md:grid-cols-4 gap-6">
        <div className="bg-white rounded-lg shadow p-6">
          <div className="flex items-center">
            <div className="p-3 rounded-full bg-blue-500 bg-opacity-20">
              <div className="w-8 h-8 bg-blue-500 rounded-full flex items-center justify-center">
                <span className="text-white font-bold text-sm">{stats.total}</span>
              </div>
            </div>
            <div className="ml-4">
              <h3 className="text-lg font-semibold text-gray-900">Total Orders</h3>
              <p className="text-sm text-gray-600">All time</p>
            </div>
          </div>
        </div>

        <div className="bg-white rounded-lg shadow p-6">
          <div className="flex items-center">
            <div className="p-3 rounded-full bg-yellow-500 bg-opacity-20">
              <div className="w-8 h-8 bg-yellow-500 rounded-full flex items-center justify-center">
                <span className="text-white font-bold text-sm">{stats.pending}</span>
              </div>
            </div>
            <div className="ml-4">
              <h3 className="text-lg font-semibold text-gray-900">Pending</h3>
              <p className="text-sm text-gray-600">Awaiting submission</p>
            </div>
          </div>
        </div>

        <div className="bg-white rounded-lg shadow p-6">
          <div className="flex items-center">
            <div className="p-3 rounded-full bg-orange-500 bg-opacity-20">
              <div className="w-8 h-8 bg-orange-500 rounded-full flex items-center justify-center">
                <span className="text-white font-bold text-sm">{stats.submitted}</span>
              </div>
            </div>
            <div className="ml-4">
              <h3 className="text-lg font-semibold text-gray-900">For Review</h3>
              <p className="text-sm text-gray-600">
                <Link to="/review" className="text-orange-600 hover:text-orange-800 underline">
                  Review now →
                </Link>
              </p>
            </div>
          </div>
        </div>

        <div className="bg-white rounded-lg shadow p-6">
          <div className="flex items-center">
            <div className="p-3 rounded-full bg-green-500 bg-opacity-20">
              <div className="w-8 h-8 bg-green-500 rounded-full flex items-center justify-center">
                <span className="text-white font-bold text-sm">{stats.approved}</span>
              </div>
            </div>
            <div className="ml-4">
              <h3 className="text-lg font-semibold text-gray-900">Approved</h3>
              <p className="text-sm text-gray-600">Ready for fulfillment</p>
            </div>
          </div>
        </div>
      </div>

      {/* Main Content Grid */}
      <div className="grid grid-cols-1 lg:grid-cols-2 gap-8">
        {/* Create Order Form */}
        <div>
          <CreateOrderForm />
        </div>

        {/* Recent Orders */}
        <div className="bg-white rounded-lg shadow p-6">
          <h3 className="text-lg font-semibold mb-4">Recent Orders</h3>
          
          {loading && <p className="text-gray-500">Loading orders...</p>}
          {error && <p className="text-red-500">{error}</p>}
          
          {!loading && !error && recentOrders.length === 0 && (
            <p className="text-gray-500">No orders yet. Create your first order!</p>
          )}

          {!loading && !error && recentOrders.length > 0 && (
            <div className="space-y-3">
              {recentOrders.map((order) => (
                <div key={order.id} className="flex items-center justify-between p-3 bg-gray-50 rounded-lg">
                  <div className="flex-1">
                    <p className="font-medium text-sm">Order #{order.id.slice(0, 8)}...</p>
                    <p className="text-xs text-gray-600">
                      {order.lines.length} item(s) • {order.submittedBy || 'Draft'}
                    </p>
                  </div>
                  <div className="text-right">
                    <span className={`inline-flex px-2 py-1 text-xs font-medium rounded-full ${
                      order.status === 0 ? "bg-yellow-100 text-yellow-800" :
                      order.status === 1 ? "bg-orange-100 text-orange-800" :
                      "bg-green-100 text-green-800"
                    }`}>
                      {order.status === 0 ? "Pending" :
                       order.status === 1 ? "For Review" : "Approved"}
                    </span>
                  </div>
                </div>
              ))}
              
              <div className="pt-3 border-t border-gray-200">
                <Link 
                  to="/review" 
                  className="text-sm text-blue-600 hover:text-blue-800 font-medium"
                >
                  View all orders →
                </Link>
              </div>
            </div>
          )}
        </div>
      </div>
    </div>
  );
}