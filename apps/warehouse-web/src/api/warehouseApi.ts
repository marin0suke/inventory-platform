import { api } from './baseApi';
import type { WarehouseOrder, ShipOrderRequest } from '../types/warehouse';

class WarehouseApi {
  /**
   * Get all approved orders ready for shipment
   */
  async getApprovedOrders(): Promise<WarehouseOrder[]> {
    return api.get<WarehouseOrder[]>('/approved-orders');
  }

  /**
   * Mark an order as shipped
   * @param orderId The ID of the order to ship
   * @param shippedBy The name of the person shipping the order
   */
  async shipOrder(orderId: string, shippedBy: string): Promise<void> {
    const request: ShipOrderRequest = { shippedBy };
    return api.post<void, ShipOrderRequest>(`/orders/${orderId}/ship`, request);
  }
}

// Create and export a singleton instance
const warehouseApi = new WarehouseApi();

export { warehouseApi };
export default warehouseApi;