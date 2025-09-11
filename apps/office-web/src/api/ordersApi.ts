import { api } from "./baseApi";

// Types matching your backend
export type OrderLine = {
  productId: string;
  quantity: number;
  unitPrice: {
    amount: number;
    currency: string;
  };
};

export type Order = {
  id: string;
  status: number;
  lines: OrderLine[];
  createdAt: string;
  submittedBy: string;
  approvedBy: string | null;
};

export type CreateOrderRequest = {
  customer: string;
  product: string;
  quantity: number;
};

export type ApproveOrderRequest = {
  orderId: string;
  approvedBy: string;
  expectedTotal: number;
};

// Orders API service
export const ordersApi = {
  // Get all orders
  getAll: (): Promise<Order[]> => {
    return api.get<Order[]>("/orders");
  },

  // Get order by ID for review
  getForReview: (orderId: string): Promise<Order> => {
    return api.get<Order>(`/orders/${orderId}/review`);
  },

  // Create new order
  create: (orderData: CreateOrderRequest): Promise<Order> => {
    return api.post<Order>("/orders", orderData);
  },

  // Approve order
  approve: (approvalData: ApproveOrderRequest): Promise<void> => {
    return api.post<void>("/orders/approve", approvalData);
  },

  // Get submitted orders (filtered client-side for now)
  getSubmitted: async (): Promise<Order[]> => {
    const allOrders = await ordersApi.getAll();
    return allOrders.filter(order => order.status === 1); // Status 1 = Submitted
  },

  // Get approved orders (filtered client-side for now)
  getApproved: async (): Promise<Order[]> => {
    const allOrders = await ordersApi.getAll();
    return allOrders.filter(order => order.status === 2); // Status 2 = Approved
  }
};

// phase 2.5 office UI - some tidying so DTO shapes are defined and all in one place.