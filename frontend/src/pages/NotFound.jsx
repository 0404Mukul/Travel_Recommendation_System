import { Link } from "react-router-dom";

function NotFound() {
  return (
    <div
      style={{
        height: "100vh",
        display: "flex",
        justifyContent: "center",
        alignItems: "center",
        flexDirection: "column",
        background: "#f5f8fc",
      }}
    >
      <h1
        style={{
          fontSize: "6rem",
          color: "#0d6efd",
        }}
      >
        404
      </h1>

      <h2>Page Not Found</h2>

      <p>
        The page you are looking for does not exist.
      </p>

      <Link
        to="/"
        style={{
          marginTop: "20px",
          padding: "12px 25px",
          background: "#0d6efd",
          color: "white",
          textDecoration: "none",
          borderRadius: "10px",
        }}
      >
        Go To Home
      </Link>
    </div>
  );
}

export default NotFound;