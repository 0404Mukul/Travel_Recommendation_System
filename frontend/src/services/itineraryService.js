import api from "./api";

export const createItinerary = async (
  itineraryData
) => {
  const response = await api.post(
    "/itineraries/create",
    itineraryData
  );

  return response.data;
};

export const getSavedItineraries =
  async () => {
    const response = await api.get(
      "/itineraries/saved"
    );

    return response.data;
  };

export const getItineraryById =
  async (id) => {
    const response = await api.get(
      `/itineraries/${id}`
    );

    return response.data;
  };

export const deleteItinerary =
  async (id) => {
    const response = await api.delete(
      `/itineraries/${id}`
    );

    return response.data;
  };