document.querySelector("#search").addEventListener("submit", (event) => {
  event.preventDefault();
  const value = document.querySelector("#query").value.trim();
  if (!value) return;
  const address = value.includes("://") || value.startsWith("localhost")
    ? value
    : /^[^\s]+\.[^\s]+$/.test(value) ? `https://${value}` : `https://www.google.com/search?q=${encodeURIComponent(value)}`;
  window.location.assign(address);
});
