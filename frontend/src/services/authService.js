import api from "./api";

export const loginUser = async (data) => {
  // Normalize email to avoid casing/whitespace mismatches
  const payload = {
    ...data,
    email: data.email?.trim().toLowerCase(),
  };

  const response = await api.post("/auth/login", payload);

  return response.data;
};

export const registerUser = async (data) => {
  const response = await api.post(
    "/auth/register",
    data
  );

  return response.data;
};