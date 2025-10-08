// TypeScript types matching the backend DTOs

export const OrderStatus = {
  Pending: "Pending",
  Submitted: "Submitted",
  Approved: "Approved",
  Shipped: "Shipped"
} as const;

export type OrderStatus = typeof OrderStatus[keyof typeof OrderStatus];

export interface OrderLine {
  productId: string;
  quantity: number;
  unitPriceAmount: number;
  unitPriceCurrency: string;
}

export interface WarehouseOrder {
  id: string;
  status: OrderStatus;
  createdAt: string; // ISO date string
  approvedBy: string | null;
  shippedAt: string | null; // ISO date string
  shippedBy: string | null;
  lines: OrderLine[];
}

// Request types
export interface ShipOrderRequest {
  shippedBy: string;
}

// API Response types
export interface GetApprovedOrdersResponse {
  data?: WarehouseOrder[];
  error?: string;
}

export interface ShipOrderResponse {
  data?: void;
  error?: string;
}