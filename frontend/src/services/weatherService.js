// weatherService.js
// Re-exports getWeatherForDestination (which handles DTO normalisation) so that
// any component that imports from weatherService.js continues to work.
export { getWeatherForDestination as getWeather } from "./recommendationService";
