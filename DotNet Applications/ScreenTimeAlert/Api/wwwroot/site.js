const POLL_MS = 5000;
const $ = id => document.getElementById(id);
const userInput = $('user');
let isActive = false;

userInput.value = localStorage.getItem('screentime.user') ?? '';

const userId = () => userInput.value.trim();
const url = (user, path = '') => `/api/screentime/${encodeURIComponent(user)}${path}`;

async function getJson(address) {
  const response = await fetch(address);
  if (!response.ok) throw new Error(`HTTP ${response.status}`);
  return response.json();
}

function showStatus(status) {
  isActive = status.isActive;
  const seconds = Math.floor(status.minutesToday * 60);
  const pad = n => String(n).padStart(2, '0');
  $('total').textContent =
    `${Math.floor(seconds / 3600)}:${pad(Math.floor(seconds / 60) % 60)}:${pad(seconds % 60)}`;
  $('bar').value = Math.min(status.minutesToday / status.limitMinutes, 1);
  $('state').textContent =
    `${isActive ? 'Counting' : 'Stopped'}. Daily limit: ${+status.limitMinutes.toFixed(2)} minutes.`;
  $('toggle').textContent = isActive ? 'Stop' : 'Start';
  document.body.classList.toggle('over', status.limitExceeded);
}

function showAlert(alert) {
  $('alert-text').textContent = alert.message;
  if (!$('alert').open) $('alert').showModal();

  if ('Notification' in window && Notification.permission === 'granted') {
    try {
      const popup = new Notification('Time for a break', {
        body: alert.message, tag: 'screen-time', requireInteraction: true
      });
      popup.onclick = () => { window.focus(); popup.close(); };
    } catch {
      // Some mobile browsers do not allow this; the on-page pop-up is still shown.
    }
  }
}

// Remembers the last alert shown, so a page reload does not repeat it.
function showNewAlerts(user, alerts) {
  const latest = alerts.at(-1);
  const key = `screentime.seen.${user.toLowerCase()}`;
  if (latest && localStorage.getItem(key) !== latest.triggeredAt) {
    localStorage.setItem(key, latest.triggeredAt);
    showAlert(latest);
  }
}

async function refresh() {
  const user = userId();
  if (!user || !userInput.checkValidity()) return;
  try {
    const [status, alerts] = await Promise.all([getJson(url(user)), getJson(url(user, '/alerts'))]);
    if (user !== userId()) return; // the name changed while loading
    showStatus(status);
    showNewAlerts(user, alerts);
    showNotice();
  } catch {
    $('notice').textContent = 'Cannot reach the server. Retrying…';
  }
}

function showNotice() {
  const blocked = !('Notification' in window) || Notification.permission === 'denied';
  $('notice').textContent = blocked
    ? 'Desktop notifications are blocked, so alerts only appear on this page.'
    : 'Keep this tab open to get the alert.';
}

$('controls').addEventListener('submit', async event => {
  event.preventDefault();
  const user = userId();
  localStorage.setItem('screentime.user', user);
  const action = isActive ? '/stop' : '/start';
  // Browsers only allow this request in response to a click.
  if ('Notification' in window && Notification.permission === 'default') {
    Notification.requestPermission().then(showNotice);
  }
  try {
    await fetch(url(user, action), { method: 'POST' });
  } catch {
    // refresh() reports connection problems.
  }
  await refresh();
});

userInput.addEventListener('change', refresh);
document.addEventListener('visibilitychange', () => { if (!document.hidden) refresh(); });
setInterval(refresh, POLL_MS);
refresh();
