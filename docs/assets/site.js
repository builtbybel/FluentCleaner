(function () {
  var root = document.documentElement, sys = window.matchMedia("(prefers-color-scheme: dark)"), saved = null;
  try { saved = localStorage.getItem("fc-theme"); } catch (e) {}
  function apply(theme) {
    if (theme) root.setAttribute("data-theme", theme); else root.removeAttribute("data-theme");
    root.setAttribute("data-dark", (theme ? theme === "dark" : sys.matches) ? "1" : "0");
  }
  apply(saved);
  sys.addEventListener("change", function () { if (!saved) apply(null); });
  document.getElementById("theme").addEventListener("click", function () {
    saved = root.getAttribute("data-dark") === "1" ? "light" : "dark";
    try { localStorage.setItem("fc-theme", saved); } catch (e) {}
    apply(saved);
  });
})();
(function () {
  const button = document.querySelector(".toggle");
  const links = document.getElementById("links");
  function menu(open) {
    button.setAttribute("aria-expanded", String(open));
    links.classList.toggle("open", open);
  }
  button.onclick = () => menu(!links.classList.contains("open"));
  document.addEventListener("click", e => { if (!button.contains(e.target)) menu(false); });
  document.addEventListener("keydown", e => {
    if (e.key === "Escape" && links.classList.contains("open")) {
      menu(false);
      button.focus();
    }
  });
})();
