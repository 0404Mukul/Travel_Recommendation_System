import api from "./api";

export const generateShareLink =
  async (itineraryId) => {
    const response = await api.post(
      `/share/${itineraryId}`
    );

    return response.data;
  };

export const getSharedItinerary = async (token) => {
    const response = await fetch(`http://localhost:5069/api/share/${token}`);
    if (!response.ok) throw new Error("Not found");

    return response.json();
};

