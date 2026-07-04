import axios from "axios";

const API_BASE_URL = "https://localhost:7132/api/Booking";

export const createBooking = async (data) => {
  const response = await axios.post(API_BASE_URL, data);
  return response.data;
};

export const getBookingsByResource = async (resourceId) => {
  const response = await axios.get(`${API_BASE_URL}/${resourceId}`);
  return response.data;
};

export const cancelBooking = async (id) => {
  const response = await axios.patch(`${API_BASE_URL}/${id}/cancel`);
  return response.data;
};
