// --- api.js ---
import axios from "axios";

const API_URL = import.meta.env.VITE_BASE_URL;

// Axios instance with predefined base URL
export const api = axios.create({
  baseURL: API_URL,
});

/**
 * Sets or removes the Authorization token in the Axios default headers.
 * This is used to authenticate requests after login.
 *
 * @param {string|null} token - JWT token to be added to the Authorization header.
 */
export function setAuthToken(token) {
  if (token) {
    api.defaults.headers.common["Authorization"] = `Bearer ${token}`;
  } else {
    delete api.defaults.headers.common["Authorization"];
  }
}

// =======================
// Auth APIs
// =======================

/**
 * Sends a login request with the provided email.
 *
 * @param {string} email - The user's email address.
 * @returns {Promise} Axios response with the authentication token.
 */
export function login(email) {
  return api.post("/api/auth/login", { email });
}

/**
 * Registers a new user with the given data.
 *
 * @param {object} userData - Contains user's personal and billing information.
 * @returns {Promise} Axios response.
 */
export function register(userData) {
  return api.post("/api/auth/register", userData);
}

// =======================
// Stripe / Payment APIs
// =======================

/**
 * Retrieves the current active subscription for the logged-in user.
 *
 * @returns {Promise} Axios response with subscription details.
 */
export function getSubscription() {
  return api.get("/api/stripe/subscription");
}

/**
 * Retrieves a list of Stripe invoices (usually subscription-based payments).
 *
 * @returns {Promise} Axios response with a list of invoices.
 */
export function getInvoices() {
  return api.get("/api/stripe/invoices");
}

/**
 * Retrieves a list of one-time payments made by the user for token purchases.
 *
 * @returns {Promise} Axios response with one-time payment records.
 */
export function getOneTimePayments() {
  return api.get("/api/buytokens/get-onetime-payments");
}

/**
 * Retrieves all available subscription plans for the user to choose from.
 *
 * @returns {Promise} Axios response with a list of subscription plans.
 */
export function getAllPlans() {
  return api.get("/api/stripe/get-all-subscriptions");
}

/**
 * Initiates a one-time token purchase by sending the desired amount and currency.
 *
 * @param {object} data - Contains amount, currency, and token quantity.
 * @returns {Promise} Axios response with Stripe Checkout URL.
 */
export function createOneTimePayment(data) {
  return api.post("/api/buytokens/pay-onetime", data);
}

/**
 * Starts a subscription checkout process for a specific Stripe price ID.
 *
 * @param {string} priceId - Stripe price identifier.
 * @returns {Promise} Axios response with Stripe Checkout URL.
 */
export function subscribeToPlan(priceId) {
  return api.post(`/api/stripe/subscribe?priceId=${priceId}`);
}

/**
 * Cancels the currently active subscription for the user.
 *
 * @returns {Promise} Axios response with cancellation result message.
 */
export function cancelSubscription() {
  return api.post("/api/stripe/cancel-subscription");
}

/**
 * Verifies the status of a Stripe Checkout session after a redirect.
 *
 * @param {string} sessionId - Stripe session ID from the URL.
 * @returns {Promise} Axios response with session and payment details.
 */
export function verifyStripeSession(sessionId) {
  return api.post("/api/stripe/verify-session", { sessionId });
}

// =======================
// File Purchase APIs
// =======================

/**
 * Retrieves a list of files available for one-time purchase and download.
 *
 * @returns {Promise} Axios response with the file metadata.
 */
export function listAvailableFiles() {
  return api.get("/api/files/list");
}

/**
 * Initiates a payment session to purchase a specific file.
 *
 * @param {string} fileId - The unique identifier of the file.
 * @returns {Promise} Axios response with Stripe Checkout URL.
 */
export function purchaseFile(fileId) {
  return api.post(`/api/files/purchase?fileId=${fileId}`);
}

/**
 * Verifies the payment session for a purchased file and returns the file blob.
 *
 * @param {string} sessionId - The Stripe session ID for the file payment.
 * @returns {Promise} Axios response with file content as a Blob.
 */
export function verifyFileDownload(sessionId) {
  return api.get(`/api/files/verify-download/${sessionId}`, {
    responseType: "blob",
  });
}
