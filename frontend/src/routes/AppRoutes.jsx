import { BrowserRouter, Routes, Route } from "react-router-dom";
import ProtectedRoute from "../components/ProtectedRoute";

import Home from "../pages/Home";
import Dashboard from "../pages/Dashboard";
import MyTripsPage from "../pages/MyTripsPage";
import WeatherPage from "../pages/WeatherPage";
import RecommendationsPage from "../pages/RecommendationsPage";
import SharedTripPage from "../pages/SharedTripPage";
import SettingsPage from "../pages/SettingsPage";
import NotFound from "../pages/NotFound";

function AppRoutes() {
  return (
    <BrowserRouter>
      <Routes>

        <Route path="/" element={<Home />} />

        <Route path="/dashboard" element={
          <ProtectedRoute><Dashboard /></ProtectedRoute>
        } />

        <Route path="/itineraries" element={
          <ProtectedRoute><MyTripsPage /></ProtectedRoute>
        } />

        <Route path="/saved" element={
          <ProtectedRoute><MyTripsPage /></ProtectedRoute>
        } />

        <Route path="/weather" element={
          <ProtectedRoute><WeatherPage /></ProtectedRoute>
        } />

        <Route path="/recommendations" element={
          <ProtectedRoute><RecommendationsPage /></ProtectedRoute>
        } />

        <Route path="/share/:token" element={<SharedTripPage />} />
        <Route path="/share" element={
          <ProtectedRoute><MyTripsPage /></ProtectedRoute>
        } />

        <Route path="/settings" element={
          <ProtectedRoute><SettingsPage /></ProtectedRoute>
        } />

        <Route path="*" element={<NotFound />} />

      </Routes>
    </BrowserRouter>
  );
}

export default AppRoutes;
