const currencyFormatter = new Intl.NumberFormat("en-US", {
  style: "currency",
  currency: "USD",
  minimumFractionDigits: 2,
});

const percentFormatter = new Intl.NumberFormat("en-US", {
  style: "percent",
  minimumFractionDigits: 2,
  maximumFractionDigits: 2,
});

const timeFormatter = new Intl.DateTimeFormat("en-US", {
  hour12: false,
  hour: "2-digit",
  minute: "2-digit",
  second: "2-digit",
});

const shortTimeFormatter = new Intl.DateTimeFormat("en-US", {
  hour12: false,
  hour: "2-digit",
  minute: "2-digit",
});

const state = {
  symbols: [],
  quotes: new Map(),
  history: new Map(),
  updates: [],
  selectedSymbol: null,
  chart: null,
  connection: null,
  intervalSeconds: 3,
};

const elements = {
  themeToggle: document.getElementById("theme-toggle"),
  themeIcon: document.getElementById("theme-icon"),
  watchlist: document.getElementById("watchlist"),
  focusedSymbol: document.getElementById("focused-symbol"),
  companyName: document.getElementById("company-name"),
  priceDisplay: document.getElementById("price-display"),
  priceChange: document.getElementById("price-change"),
  dayHigh: document.getElementById("day-high"),
  dayLow: document.getElementById("day-low"),
  prevClose: document.getElementById("prev-close"),
  lastUpdated: document.getElementById("last-updated"),
  refreshButton: document.getElementById("refresh-symbol"),
  activityFeed: document.getElementById("activity-feed"),
  connectionStatus: document.getElementById("connection-status"),
  priceChart: document.getElementById("price-chart"),
};

const THEME_STORAGE_KEY = "skyline.theme";

function setTheme(mode) {
  const root = document.documentElement;
  const themeName = mode === "dark" ? "business" : "corporate";
  root.setAttribute("data-theme", themeName);
  localStorage.setItem(THEME_STORAGE_KEY, mode);

  if (elements.themeIcon) {
    elements.themeIcon.setAttribute("icon", mode === "dark" ? "lucide:sun" : "lucide:moon");
  }

  const label = elements.themeToggle?.querySelector("span:nth-child(2)");
  if (label) {
    label.textContent = mode === "dark" ? "Light" : "Dark";
  }

  if (state.chart) {
    rebuildChart();
  }
}

function toggleTheme() {
  const current = localStorage.getItem(THEME_STORAGE_KEY) ?? "light";
  setTheme(current === "light" ? "dark" : "light");
}

async function fetchJson(url) {
  const response = await fetch(url);
  if (!response.ok) {
    throw new Error(`Request to ${url} failed with ${response.status}`);
  }
  return response.json();
}

function ensureHistory(symbol, price, timestamp, reset = false) {
  const history = reset ? [] : [...(state.history.get(symbol) ?? [])];
  history.push({ price, timestamp });
  if (history.length > 60) {
    history.shift();
  }
  state.history.set(symbol, history);
}

function formatChange(change, changePercent) {
  const trend = change > 0 ? "up" : change < 0 ? "down" : "flat";
  const sign = trend === "up" ? "+" : trend === "down" ? "−" : "";
  const className = `change-indicator change-indicator--${trend}`;
  const icon =
    trend === "up" ? "mdi:trending-up" : trend === "down" ? "mdi:trending-down" : "mdi:minus";

  const value = currencyFormatter.format(Math.abs(change));
  const percent = percentFormatter.format(Math.abs(changePercent) / 100);
  const content = `${sign}${value} (${sign}${percent})`;

  return { className, content, trend, icon, sign };
}

function renderWatchlist() {
  elements.watchlist.innerHTML = "";

  state.symbols.forEach((symbol) => {
    const quote = state.quotes.get(symbol);
    const isActive = state.selectedSymbol === symbol;
    const item = document.createElement("button");
    item.type = "button";
    item.className = ["watchlist-item", isActive ? "watchlist-item--active" : ""].join(" ").trim();

    const change = quote ? formatChange(quote.change, quote.changePercent) : null;
    const changeIndicatorClass = change ? change.className : "change-indicator change-indicator--flat";
    const changeIcon = change?.icon ?? "mdi:minus";
    const priceText = quote ? currencyFormatter.format(quote.price) : "—";
    const changeContent = change ? change.content : "—";

    item.innerHTML = `
      <span class="watchlist-item__symbol">
        <span class="watchlist-item__ticker">${symbol}</span>
        <span class="watchlist-item__company">${quote?.companyName ?? ""}</span>
      </span>
      <span class="watchlist-item__metrics">
        <span class="watchlist-item__price">${priceText}</span>
        <span class="${changeIndicatorClass}">
          <iconify-icon data-icon="${changeIcon}" aria-hidden="true"></iconify-icon>
          <span>${changeContent}</span>
        </span>
      </span>
    `;

    item.addEventListener("click", () => setSelectedSymbol(symbol));
    elements.watchlist.appendChild(item);
  });
}

function renderHero() {
  if (!state.selectedSymbol) {
    return;
  }

  const quote = state.quotes.get(state.selectedSymbol);
  if (!quote) {
    return;
  }

  const change = formatChange(quote.change, quote.changePercent);
  elements.focusedSymbol.textContent = quote.symbol;
  elements.companyName.textContent = quote.companyName ?? quote.symbol;
  elements.priceDisplay.textContent = currencyFormatter.format(quote.price);
  elements.dayHigh.textContent = currencyFormatter.format(quote.high);
  elements.dayLow.textContent = currencyFormatter.format(quote.low);
  elements.prevClose.textContent = currencyFormatter.format(quote.previousClose);

  elements.priceChange.className = `${change.className} change-indicator--hero`;
  elements.priceChange.innerHTML = `
    <iconify-icon data-icon="${change.icon}" aria-hidden="true"></iconify-icon>
    <span>${change.content}</span>
  `;
}

function renderFeed() {
  elements.activityFeed.innerHTML = "";

  state.updates.forEach((entry) => {
    const change = formatChange(entry.change, entry.changePercent);
    const container = document.createElement("div");
    container.className = "activity-entry animate-fade-in";
    container.innerHTML = `
      <div class="activity-entry__row">
        <div>
          <span class="activity-entry__symbol">${entry.symbol}</span>
          <span class="activity-entry__timestamp">${timeFormatter.format(entry.timestamp)}</span>
        </div>
        <span class="activity-entry__price">${currencyFormatter.format(entry.price)}</span>
      </div>
      <div class="activity-entry__row activity-entry__row--secondary">
        <span class="activity-entry__change ${change.className}">
          <iconify-icon data-icon="${change.icon}" aria-hidden="true"></iconify-icon>
          ${change.content}
        </span>
      </div>
    `;
    elements.activityFeed.appendChild(container);
  });
}

function updateChart() {
  if (!state.chart || !state.selectedSymbol) {
    return;
  }

  const history = state.history.get(state.selectedSymbol) ?? [];
  const labels = history.map((h) => shortTimeFormatter.format(h.timestamp));
  const prices = history.map((h) => h.price);

  state.chart.data.labels = labels;
  state.chart.data.datasets[0].data = prices;
  state.chart.update("none");
}

function rebuildChart() {
  if (state.chart) {
    state.chart.destroy();
  }

  const ctx = elements.priceChart.getContext("2d");
  const gradient = ctx.createLinearGradient(0, 0, 0, 160);
  gradient.addColorStop(0, "rgba(59, 130, 246, 0.65)");
  gradient.addColorStop(1, "rgba(59, 130, 246, 0.05)");

  state.chart = new Chart(ctx, {
    type: "line",
    data: {
      labels: [],
      datasets: [
        {
          label: "Price",
          data: [],
          tension: 0.35,
          fill: true,
          backgroundColor: gradient,
          borderColor: "rgba(59, 130, 246, 0.9)",
          pointRadius: 0,
          borderWidth: 2.4,
        },
      ],
    },
    options: {
      responsive: true,
      maintainAspectRatio: false,
      scales: {
        x: {
          display: false,
        },
        y: {
          display: false,
        },
      },
      plugins: {
        legend: { display: false },
        tooltip: {
          mode: "index",
          intersect: false,
          callbacks: {
            label: (context) => currencyFormatter.format(context.parsed.y),
          },
        },
      },
      animation: { duration: 0 },
    },
  });

  updateChart();
}

function setSelectedSymbol(symbol) {
  if (state.selectedSymbol === symbol) {
    return;
  }
  state.selectedSymbol = symbol;
  renderWatchlist();
  renderHero();
  updateChart();
}

function pushUpdateEntry(entry) {
  state.updates.unshift(entry);
  if (state.updates.length > 20) {
    state.updates.pop();
  }
  renderFeed();
}

function upsertQuote(quote, { resetHistory = false, pushFeedEntry = false } = {}) {
  state.quotes.set(quote.symbol, quote);
  ensureHistory(quote.symbol, quote.price, new Date(quote.lastUpdatedUtc ?? Date.now()), resetHistory);

  if (pushFeedEntry) {
    pushUpdateEntry({
      symbol: quote.symbol,
      price: quote.price,
      change: quote.change,
      changePercent: quote.changePercent,
      timestamp: new Date(quote.lastUpdatedUtc ?? Date.now()),
    });
  }

  if (state.selectedSymbol === quote.symbol) {
    renderHero();
    updateChart();
  }
  renderWatchlist();
}

function handleSnapshot(quote) {
  upsertQuote(quote, { resetHistory: true, pushFeedEntry: true });
  updateLastUpdated(new Date(quote.lastUpdatedUtc ?? Date.now()));
}

function handleUpdate(update) {
  const current = state.quotes.get(update.symbol);
  if (!current) {
    return;
  }

  const merged = {
    ...current,
    price: update.price,
    change: update.change,
    changePercent: update.changePercent,
    previousClose: current.price,
    high: Math.max(current.high, update.price),
    low: current.low <= 0 ? update.price : Math.min(current.low, update.price),
    lastUpdatedUtc: update.timestampUtc,
  };

  upsertQuote(merged, { pushFeedEntry: true });
  updateLastUpdated(new Date(update.timestampUtc));
}

function updateLastUpdated(timestamp) {
  elements.lastUpdated.textContent = timeFormatter.format(timestamp);
}

function updateConnectionStatus(status) {
  if (!elements.connectionStatus) {
    return;
  }

  const badge = elements.connectionStatus;
  const icon = badge.querySelector(".status-pill__icon");
  const label = badge.querySelector("span:last-child");

  badge.classList.remove("status-pill--inline", "status-pill--warning", "status-pill--error");
  icon?.classList.remove("status-pill__icon--warning", "status-pill__icon--error");

  switch (status) {
    case "connected":
      badge.classList.add("status-pill--inline");
      if (label) {
        label.textContent = "Live";
      }
      break;
    case "reconnecting":
      badge.classList.add("status-pill--warning");
      icon?.classList.add("status-pill__icon--warning");
      if (label) {
        label.textContent = "Reconnecting…";
      }
      break;
    case "disconnected":
      badge.classList.add("status-pill--error");
      icon?.classList.add("status-pill__icon--error");
      if (label) {
        label.textContent = "Offline";
      }
      break;
  }
}

async function connectSignalR() {
  state.connection = new signalR.HubConnectionBuilder().withUrl("/hubs/stocks").withAutomaticReconnect().build();

  state.connection.on("ReceiveSnapshot", handleSnapshot);
  state.connection.on("ReceiveUpdate", handleUpdate);

  state.connection.onreconnecting(() => updateConnectionStatus("reconnecting"));
  state.connection.onreconnected(async () => {
    updateConnectionStatus("connected");
    await subscribeToSymbols();
  });
  state.connection.onclose(() => updateConnectionStatus("disconnected"));

  await state.connection.start();
  updateConnectionStatus("connected");
  await subscribeToSymbols();
}

async function subscribeToSymbols() {
  if (!state.connection) {
    return;
  }
  for (const symbol of state.symbols) {
    await state.connection.invoke("Subscribe", symbol);
  }
}

async function loadInitialQuotes() {
  await Promise.all(
    state.symbols.map(async (symbol) => {
      const quote = await fetchJson(`/api/stocks/${symbol}`);
      upsertQuote(quote, { resetHistory: true, pushFeedEntry: true });
      return quote;
    })
  );

  if (!state.selectedSymbol && state.symbols.length > 0) {
    setSelectedSymbol(state.symbols[0]);
  }
}

async function refreshCurrentSymbol() {
  if (!state.selectedSymbol) {
    return;
  }
  elements.refreshButton?.classList.add("loading");
  try {
    const quote = await fetchJson(`/api/stocks/${state.selectedSymbol}/refresh`);
    upsertQuote(quote, { resetHistory: true, pushFeedEntry: true });
    updateLastUpdated(new Date(quote.lastUpdatedUtc ?? Date.now()));
  } catch (error) {
    console.error(error);
  } finally {
    elements.refreshButton?.classList.remove("loading");
  }
}

async function bootstrap() {
  const savedTheme = localStorage.getItem(THEME_STORAGE_KEY) ?? "light";
  setTheme(savedTheme);
  elements.themeToggle?.addEventListener("click", toggleTheme);
  elements.refreshButton?.addEventListener("click", refreshCurrentSymbol);

  rebuildChart();

  try {
    const config = await fetchJson("/api/config");
    state.symbols = config.symbols ?? [];
    state.intervalSeconds = config.intervalSeconds ?? 3;
    renderWatchlist();

    await loadInitialQuotes();
    await connectSignalR();
  } catch (error) {
    console.error("Failed to bootstrap dashboard", error);
    updateConnectionStatus("disconnected");
  }
}

bootstrap();

