// Base API configuration and service
const API_BASE_URL = "http://localhost:5075"; // Warehouse BFF port

interface ApiResponse<T> { // response shape from services. type of data can be specified per call.
  data?: T;
  error?: string;
}

class ApiError extends Error { // custom error type. adds extra fields.
  public status: number;
  public response?: Response;

  constructor(message: string, status: number, response?: Response) {
    super(message);
    this.name = "ApiError";
    this.status = status;
    this.response = response;
  }
}

class BaseApi {
  private baseUrl: string;

  constructor(baseUrl: string = API_BASE_URL) { // allows passing of a diff base URL for tests or other backends.
    this.baseUrl = baseUrl;
  }

  private async handleResponse<T>(response: Response): Promise<T> { // helper that checks the HTTP status and parses JSON.
    if (!response.ok) {
      const errorText = await response.text();
      throw new ApiError(
        `HTTP ${response.status}: ${errorText || response.statusText}`,
        response.status,
        response
      );
    }

    // Handle no content responses
    if (response.status === 204) {
      return {} as T;
    }

    try {
      return await response.json();
    } catch {
      throw new ApiError("Invalid JSON response", response.status, response);
    }
  } // centralises error handling so each HTTP doesn't have to duplicate the same code.

  private async request<T>( // builds full URL by concatenating baseUrl and endpoint.
    endpoint: string,
    options: RequestInit = {}
  ): Promise<T> {
    const url = `${this.baseUrl}${endpoint}`;

    const defaultHeaders: HeadersInit = {
      "Content-Type": "application/json",
    };

    const config: RequestInit = {
      ...options,
      headers: {
        ...defaultHeaders,
        ...options.headers,
      },
    };

    try {
      const response = await fetch(url, config);
      return await this.handleResponse<T>(response);
    } catch (error) {
      if (error instanceof ApiError) {
        throw error;
      }
      throw new ApiError(`Network error: ${error}`, 0);
    }
  }

  // HTTP Methods - convenience wrappers. pass endpoint and optionally, data. they call request with the correct method and body.
  async get<T>(endpoint: string, options?: RequestInit): Promise<T> {
    return this.request<T>(endpoint, { ...options, method: "GET" });
  }

  async post<TResponse, TRequest = unknown>(
    endpoint: string,
    data?: TRequest,
    options?: RequestInit
  ): Promise<TResponse> {
    return this.request<TResponse>(endpoint, {
      ...options,
      method: "POST",
      body: data !== undefined ? JSON.stringify(data) : undefined,
    });
  }

  async put<TResponse, TRequest = unknown>(
    endpoint: string,
    data?: TRequest,
    options?: RequestInit
  ): Promise<TResponse> {
    return this.request<TResponse>(endpoint, {
      ...options,
      method: "PUT",
      body: data !== undefined ? JSON.stringify(data) : undefined,
    });
  }

  async delete<T>(endpoint: string, options?: RequestInit): Promise<T> {
    return this.request<T>(endpoint, { ...options, method: "DELETE" });
  }
}

// Create and export a singleton instance
const api = new BaseApi();

export { api, ApiError };
export type { ApiResponse };