const API = ""; // same origin as the API

const yearListEl = document.getElementById("year-list");
const yearTitleEl = document.getElementById("year-title");
const calendarGridEl = document.getElementById("calendar-grid");
const dayDetailEl = document.getElementById("day-detail");
const detailDayEl = document.getElementById("detail-day");
const detailPart1El = document.getElementById("detail-part1");
const detailPart2El = document.getElementById("detail-part2");
const closeDetailEl = document.getElementById("close-detail");

let selectedYear = null;

async function loadYears() {
    const res = await fetch(`${API}/api/aoc/years`);
    if (!res.ok) {
        yearListEl.innerHTML = `<li style="color:#fca5a5;">Failed to load years</li>`;
        return;
    }
    const years = await res.json();
    yearListEl.innerHTML = "";
    years.forEach((y) => {
        const li = document.createElement("li");
        li.textContent = y.year;
        li.addEventListener("click", () => selectYear(y.year));
        yearListEl.appendChild(li);
    });

    // Auto-select the most recent year so the calendar shows something immediately.
    if (years.length) {
        selectYear(years[years.length - 1].year);
    }
}

async function selectYear(year) {
    selectedYear = year;
    yearTitleEl.textContent = `Advent of Code ${year}`;

    // Update active state in sidebar
    Array.from(yearListEl.children).forEach(
        (li) => (li.className = li.textContent == year ? "active" : "")
    );

    calendarGridEl.innerHTML = "";

    const res = await fetch(`${API}/api/aoc/years/${year}/days`);
    if (!res.ok) {
        calendarGridEl.innerHTML = `<div style="color:#fca5a5;">Failed to load days</div>`;
        return;
    }
    const days = await res.json();

    days.forEach((d) => {
        const kind = (d.hasPart1 && d.hasPart2) ? "completed"
                   : (d.hasPart1 || d.hasPart2) ? "partial"
                   : "not-implemented";
        const cell = document.createElement("div");
        cell.className = `day ${kind}`;
        cell.textContent = d.day;
        cell.title = `Day ${d.day} - click to view results`;
        cell.addEventListener("click", () => showDay(year, d.day));
        calendarGridEl.appendChild(cell);
    });

    dayDetailEl.classList.remove("visible");
}

async function showDay(year, day) {
    detailDayEl.textContent = day;
    detailPart1El.className = "part loading";
    detailPart1El.textContent = "Loading Part 1…";
    detailPart2El.className = "part loading";
    detailPart2El.textContent = "Loading Part 2…";
    dayDetailEl.classList.add("visible");

    const [p1Res, p2Res] = await Promise.all([
        fetch(`${API}/api/aoc/years/${year}/day/${day}/part1`),
        fetch(`${API}/api/aoc/years/${year}/day/${day}/part2`),
    ]);

    await renderResult(detailPart1El, p1Res);
    await renderResult(detailPart2El, p2Res);
}

async function renderResult(el, res) {
    if (!res.ok) {
        el.className = "part missing";
        el.textContent = `Result: No answer yet`;
        return;
    }
    const result = await res.json();
    el.className = "part ok";
    el.textContent = `Result: ${JSON.stringify(result)}`;
}

closeDetailEl.addEventListener("click", () => {
    dayDetailEl.classList.remove("visible");
});

// Clicking the backdrop closes the panel
dayDetailEl.addEventListener("click", (e) => {
    if (e.target === dayDetailEl) {
        dayDetailEl.classList.remove("visible");
    }
});

loadYears();
