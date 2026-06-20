# 🌍 TravelMate — AI-Powered Travel Recommendation System

TravelMate is a full-stack travel planning web application that uses AI to generate personalised itineraries, recommend destinations, and provide real-time weather insights — all in one place.

---

## 🛠 Tech Stack

| Layer | Technology |
|---|---|
| Frontend | React.js, Axios, React Router |
| Backend | ASP.NET Core (.NET 8), C# |
| Database | MySQL + Entity Framework Core |
| Weather API | OpenWeatherMap API |
| Auth | JWT (JSON Web Tokens) |

---

## ✨ Features

### 🔐 Authentication
- User registration and login with JWT-based authentication
- Protected routes — only logged-in users can generate and save itineraries

### 🤖 AI Itinerary Generator
- Enter any destination, budget, and interests
- Backend scoring engine matches your input to a curated destination catalog
- Generates a personalised 3-day day-by-day itinerary with hotel and activity recommendations
- Live weather data fetched from OpenWeatherMap and embedded in the itinerary

### 🌤 Weather Page
- Search real-time weather for any city
- Displays temperature, humidity, wind speed, and travel suitability score
- Shows best time to visit and travel advice based on current conditions

### 📋 My Trips
- All generated itineraries are saved to your account
- View, revisit, or delete any past trip

### 🔗 Share Itinerary
- Generate a public share link for any saved itinerary
- Anyone with the link can view the full itinerary — no login required
- Share page shows destination, weather, budget, and full day-by-day plan

### 🗺 Recommendations Page
- AI-powered destination recommendations based on your budget and interests
- Displays recommended hotels, activities, and a match score

### ⚙️ Settings
- Manage your account preferences

---

## 🏗 Project Structure

```
TravelMate/
├── FrontendOut/                  # React frontend
│   └── src/
│       ├── pages/
│       │   ├── Dashboard.jsx         # Itinerary generator
│       │   ├── WeatherPage.jsx       # Weather search
│       │   ├── RecommendationsPage.jsx
│       │   ├── MyTripsPage.jsx
│       │   ├── SharedTripPage.jsx    # Public share view
│       │   └── SettingsPage.jsx
│       ├── services/
│       │   ├── api.js                # Axios instance with JWT
│       │   ├── authService.js
│       │   ├── recommendationService.js
│       │   ├── weatherService.js
│       │   ├── itineraryService.js
│       │   └── shareService.js
│       └── context/
│           └── AuthContext.js
│
└── backend/AuthAPI/              # ASP.NET Core backend
    ├── Controllers/
    │   ├── AuthController.cs         # Register / Login
    │   ├── ItinerariesController.cs  # Create / Get / Delete itineraries
    │   ├── ShareController.cs        # Generate & view share links
    │   └── WeatherController.cs      # Proxy to OpenWeatherMap
    ├── Services/
    │   ├── RecommendationService.cs  # Destination scoring engine
    │   ├── DestinationCatalogService.cs  # 15-destination catalog (India + World)
    │   ├── ItineraryGeneratorService.cs  # Day-by-day itinerary builder
    │   ├── TravelRecommendationEngine.cs
    │   └── WeatherService.cs
    ├── Entities/
    │   ├── User.cs
    │   ├── Itinerary.cs
    │   └── SharedLink.cs
    └── Data/
        └── AppDbContext.cs
```

---

## 🚀 Getting Started

### Prerequisites
- [Node.js](https://nodejs.org/) (v18+)
- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- [MySQL](https://www.mysql.com/) (v8+)
- OpenWeatherMap API key — free at [openweathermap.org](https://openweathermap.org/api)

---

### 1. Clone the repository

```bash
git clone https://github.com/0404Mukul/Travel_Recommendation_System.git
cd Travel_Recommendation_System
```

---

### 2. Backend Setup

```bash
cd backend/AuthAPI
```

Edit `appsettings.json` and fill in your values:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=travelmate;User=root;Password=yourpassword;"
  },
  "JwtSettings": {
    "SecretKey": "your-secret-key-min-32-chars",
    "Issuer": "TravelMateAPI",
    "Audience": "TravelMateClient"
  },
  "WeatherApi": {
    "ApiKey": "your-openweathermap-api-key",
    "BaseUrl": "https://api.openweathermap.org/data/2.5"
  }
}
```

Run the database migrations:

```bash
dotnet ef database update
```

If `ItineraryText` column is missing, run this SQL manually:

```sql
ALTER TABLE Itineraries ADD COLUMN ItineraryText LONGTEXT NULL DEFAULT NULL;
```

Start the backend:

```bash
dotnet run
# Runs on http://localhost:5069
```

---

### 3. Frontend Setup

```bash
cd FrontendOut
npm install
npm start
# Runs on http://localhost:3000
```

---

## 🔄 How It Works

### Itinerary Generation Flow

```
User enters Destination + Budget + Interests
        ↓
Frontend → POST /api/itineraries/create
        ↓
Backend fetches live weather from OpenWeatherMap
        ↓
RecommendationService scores all catalog destinations
(60% name match · 20% budget fit · 15% interests · 5% rating)
        ↓
ItineraryGeneratorService builds a 3-day plan
using matched hotels + activities, weather-adjusted ordering
        ↓
Itinerary saved to MySQL (with ItineraryText)
        ↓
Response returned to frontend → Dashboard renders the plan
```

### Share Link Flow

```
User clicks Share on a saved trip
        ↓
Frontend → POST /api/share/{itineraryId}
        ↓
Backend generates a unique token, saves to SharedLinks table
Returns → http://localhost:3000/share/{token}
        ↓
Anyone opens the link → SharedTripPage loads
        ↓
Frontend → GET /api/share/{token}  (no login required)
        ↓
Backend returns destination, weather, itinerary text
```

---

## 🌐 API Endpoints

| Method | Endpoint | Auth | Description |
|---|---|---|---|
| POST | `/api/auth/register` | No | Register new user |
| POST | `/api/auth/login` | No | Login, returns JWT |
| GET | `/api/weather/{city}` | No | Get weather for city |
| POST | `/api/itineraries/create` | JWT | Generate + save itinerary |
| GET | `/api/itineraries/saved` | JWT | Get all saved itineraries |
| GET | `/api/itineraries/{id}` | JWT | Get single itinerary |
| DELETE | `/api/itineraries/{id}` | JWT | Delete itinerary |
| POST | `/api/share/{itineraryId}` | JWT | Generate share link |
| GET | `/api/share/{token}` | No | View shared itinerary |

---

## 🗺 Supported Destinations

### India
Rishikesh · Goa · Jaipur · Mumbai · Manali · Varanasi · Kerala · Agra

### International
Paris · Tokyo · Bali · Dubai · Barcelona · New York

> Any city can be entered — if it's not in the catalog, the closest match by name, budget, and interests is used and local weather is always fetched live.

---

## 📸 Pages Overview

| Page | Description |
|---|---|
| Home | Landing page with login / register |
| Dashboard | Generate AI itinerary |
| Weather | Search live weather for any city |
| Recommendations | AI destination suggestions |
| My Trips | View and manage saved itineraries |
| Share Page | Public view of a shared trip |
| Settings | Account settings |

---

## 👤 Author

**Mukul** — [github.com/0404Mukul](https://github.com/0404Mukul)
