module.exports = {
  content: ["./index.html", "./src/**/*.{ts,tsx}"],
  theme: {
    extend: {
      colors: {
        sand: "#f3e6d3",
        clay: "#c66a3d",
        night: "#13222c",
        saffron: "#d79a2b",
        mint: "#9fc5a6"
      },
      fontFamily: {
        display: ["'Space Grotesk'", "sans-serif"],
        body: ["'Manrope'", "sans-serif"]
      },
      boxShadow: {
        card: "0 20px 60px rgba(19, 34, 44, 0.12)"
      }
    }
  },
  plugins: []
};

