export function ThemeToggle() {
  const toggleTheme = () => {
    document.documentElement.classList.toggle("dark");
  };

  return (
    <button className="rounded-full border border-white/20 px-4 py-2 text-sm text-white" onClick={toggleTheme}>
      Theme
    </button>
  );
}

