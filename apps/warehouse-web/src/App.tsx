import { useState } from 'react';
import warehouseApi from './api/warehouseApi';
import { ApiError } from './api/baseApi';

function App() {
  const [apiStatus, setApiStatus] = useState<string>('Not tested');
  const [isLoading, setIsLoading] = useState(false);

  const testApiConnection = async () => {
    setIsLoading(true);
    try {
      const orders = await warehouseApi.getApprovedOrders();
      setApiStatus(`Success! Found ${orders.length} approved orders`);
    } catch (error) {
      if (error instanceof ApiError) {
        setApiStatus(`API Error: ${error.message}`);
      } else {
        setApiStatus(`Network Error: ${error}`);
      }
    } finally {
      setIsLoading(false);
    }
  };

  return (
    <div className="min-h-screen bg-gray-50">
      <header className="bg-white shadow">
        <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
          <div className="flex justify-between items-center py-6">
            <div className="flex items-center">
              <h1 className="text-3xl font-bold text-gray-900">
                Warehouse Management
              </h1>
            </div>
            <div className="flex items-center space-x-4">
              <span className="text-sm text-gray-500">Inventory Platform</span>
            </div>
          </div>
        </div>
      </header>

      <main className="max-w-7xl mx-auto py-6 sm:px-6 lg:px-8">
        <div className="px-4 py-6 sm:px-0">
          <div className="border-4 border-dashed border-gray-200 rounded-lg p-8">
            <div className="text-center">
              <h2 className="text-xl font-semibold text-gray-900 mb-4">
                API Client Test
              </h2>
              <p className="text-gray-600 mb-6">
                Test the connection to the Warehouse BFF API
              </p>

              <button
                onClick={testApiConnection}
                disabled={isLoading}
                className="bg-blue-500 hover:bg-blue-700 disabled:bg-gray-400 text-white font-bold py-2 px-4 rounded mb-4"
              >
                {isLoading ? 'Testing...' : 'Test API Connection'}
              </button>

              <div className="mt-4 p-4 bg-gray-100 rounded">
                <p className="text-sm">
                  <strong>Status:</strong> {apiStatus}
                </p>
              </div>

              <p className="text-xs text-gray-500 mt-4">
                Make sure the Warehouse BFF is running on http://localhost:5075
              </p>
            </div>
          </div>
        </div>
      </main>
    </div>
  )
}

export default App
