import AuthTabs from "../components/AuthTabs";
import "../styles/home.css";

function Home() {
  return (
    <div className="home-container">

      <div className="overlay"></div>

      <div className="plane">
        ✈️
      </div>

      <div className="content">

        <div className="left-section">

          <h1>🌍 TravelMate AI</h1>

          <h2>Explore The World</h2>

          <h4 className="subtitle">
            Discover Your Next Adventure
          </h4>

          <p className="hero-text">
            Plan unforgettable journeys with AI.
            Discover destinations, hotels,
            weather insights, and personalized
            travel experiences within your budget.
          </p>

          <ul className="feature-list">
            <li>✓ Personalized Trips</li>
            <li>✓ Budget Planning</li>
            <li>✓ Weather Insights</li>
            <li>✓ Shareable Itineraries</li>
          </ul>

          <div className="stats">

            <div className="stat-box">
              <h3>10K+</h3>
              <p>Travelers</p>
            </div>

            <div className="stat-box">
              <h3>500+</h3>
              <p>Destinations</p>
            </div>

            <div className="stat-box">
              <h3>50K+</h3>
              <p>Trips Planned</p>
            </div>

          </div>

        </div>

        <div className="right-section">
          <AuthTabs />
        </div>

      </div>

    </div>
  );
}

export default Home;