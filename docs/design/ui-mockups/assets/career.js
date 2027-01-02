// Created: December 25, 2026. Purpose: shared behaviour for the career mockups. Not client code.
const ME = 0, C = LEAGUE.clubs, FX = LEAGUE.fx, KEY = 'sxi-mock-played';
const HUES = [206,12,140,350,42,268,176,24,220,96,320,190,358,56,250,128,30,300,210,8];
const POS = ['GK','DF','MF','FW'];
let played = 5;
try { played = Math.min(38, Math.max(0, +(sessionStorage.getItem(KEY) ?? 5))); } catch (e) {}
const setPlayed = n => { played = n; try { sessionStorage.setItem(KEY, n); } catch (e) {} };
const $ = s => document.querySelector(s);
const initials = n => n.split(' ').filter(w => w !== 'FC').map(w => w[0]).join('').slice(0, 2);
const crest = (c, l) => `<span class="crest ${l ? 'l' : ''}" style="background:hsl(${HUES[c]} 48% 32%)" aria-hidden="true">${initials(C[c].n)}</span>`;
const matchDate = r => new Date(2026, 7, 8 + 7 * r);                         // matchday 1 = Saturday 8 August 2026
const fmt = (d, o) => d.toLocaleDateString('en-GB', o || { weekday: 'short', day: 'numeric', month: 'short' });
const today = () => played ? matchDate(played - 1) : new Date(2026, 7, 1);
const ord = n => n + (n % 100 > 10 && n % 100 < 14 ? 'th' : ['th','st','nd','rd'][n % 10] || 'th');
const mine = FX.filter(f => f[1] === ME || f[2] === ME).sort((a, b) => a[0] - b[0]);
const res = (f, c) => { const d = (f[3] - f[4]) * (f[1] === c ? 1 : -1); return d > 0 ? 'W' : d < 0 ? 'L' : 'D'; };
const word = { W: 'Won', D: 'Drew', L: 'Lost' };
function table(n = played) {
  const t = C.map((c, i) => ({ i, p:0, w:0, d:0, l:0, f:0, a:0, pts:0 }));
  FX.filter(f => f[0] < n).forEach(([, h, a, x, y]) => [[h, x, y], [a, y, x]].forEach(([c, g, k]) => {
    const r = t[c]; r.p++; r.f += g; r.a += k; if (g > k) { r.w++; r.pts += 3; } else if (g === k) { r.d++; r.pts++; } else r.l++; }));
  return t.sort((x, y) => y.pts - x.pts || (y.f - y.a) - (x.f - x.a) || y.f - x.f || x.i - y.i);
}
const place = (c, n) => table(n).findIndex(r => r.i === c) + 1;
const formOf = (c, n = played) => FX.filter(f => f[0] < n && (f[1] === c || f[2] === c)).sort((a, b) => a[0] - b[0]).slice(-5).reverse().map(f => res(f, c));
const formHtml = a => a.length ? `<span class="form" aria-label="Form, latest first: ${a.map(x => word[x]).join(', ')}">${a.map(x => `<b class="${x}" aria-hidden="true">${x}</b>`).join('')}</span>` : '<span class="muted">No matches yet</span>';
// Illustrative scorers and match figures, repeatable for each fixture.
const rng = s => () => { s = Math.imul(s ^ s >>> 15, 2246822519) + 0x6D2B79F5 | 0; let t = Math.imul(s ^ s >>> 13, 3266489917); return ((t ^ t >>> 16) >>> 0) / 4294967296; };
function facts(f) {
  const r = rng(f[0] * 7919 + f[1] * 101 + f[2] * 13 + 5); for (let i = 0; i < 4; i++) r();
  const side = (c, g) => { const xi = C[c].s.filter(p => p[3] && p[1] > 0), w = xi.map(p => [0, .3, 1, 3][p[1]]), sum = w.reduce((a, b) => a + b);
    const goals = Array.from({ length: g }, () => { let u = r() * sum, k = 0; while ((u -= w[k]) > 0 && k < xi.length - 1) k++; return { who: xi[k][0], min: 1 + Math.floor(r() * 90) }; }).sort((a, b) => a.min - b.min);
    const sot = g + 1 + Math.floor(r() * 4), sh = sot + 4 + Math.floor(r() * 7); return { goals, sot, sh, xg: Math.max(.3, g * .55 + sh * .045 + r() * .4).toFixed(1), pc: 74 + Math.floor(r() * 15), tk: 9 + Math.floor(r() * 10) }; };
  const a = side(f[1], f[3]), b = side(f[2], f[4]); a.pos = 40 + Math.floor(r() * 21); b.pos = 100 - a.pos; return [a, b];
}
function shell(current) {
  const links = [['Career Home.html','Home'],['Squad Screen.html','Squad'],['Fixtures.html','Fixtures'],['Transfers.html','Transfers'],['Club Finances.html','Finances']];
  $('#bar').innerHTML = `<div class="me">${crest(ME)}${C[ME].n}</div><nav aria-label="Career">${links.map(([h, t]) => `<a href="${h}"${t === current ? ' aria-current="page"' : ''}>${t}</a>`).join('')}</nav><div class="sp"></div>
    <div class="when new"><b>${fmt(today(), { weekday:'short', day:'numeric', month:'short', year:'numeric' })}</b><span>Season 2026/27 · ${played} of 38 played</span></div>
    <div class="menu"><button class="btn" id="save" aria-expanded="false">Menu</button><div class="pop" id="pop" hidden>${[1,2,3].map(i => `<button data-a="save"><span>Save to slot ${i}</span><small>${i === 1 ? 'Matchday 5, 15th' : 'Empty'}</small></button>`).join('')}<hr><button data-a="opt" class="new"><span>Options</span></button><button data-a="main"><span>Return to main menu</span></button><button data-a="exit" class="new"><span>Exit game</span></button></div></div>
    <button class="btn go" id="go">${played < 38 ? `Play matchday ${played + 1}` : 'Start next season'}<i></i></button>`;
  const pop = $('#pop'), save = $('#save'), show = v => { pop.hidden = !v; save.setAttribute('aria-expanded', v); };
  save.onclick = e => { e.stopPropagation(); show(pop.hidden); };
  const act = { save: b => { b.querySelector('small').textContent = 'Saved just now'; }, main: () => { location.href = 'Main Menu.html'; },
    opt: () => { show(false); save.focus(); openOptions(); },
    exit: () => { show(false); save.focus(); openExit(`${played ? `Your career autosaved after matchday ${played}.` : 'Your career autosaved when it started.'} Changes since then are lost unless you save them.`); } };
  pop.querySelectorAll('button').forEach(b => b.onclick = () => act[b.dataset.a](b));
  document.onclick = e => { if (!pop.contains(e.target)) show(false); };
  document.onkeydown = e => { if (e.key === 'Escape' && !pop.hidden) { show(false); save.focus(); } };
  $('#go').onclick = play;
}
function play() {
  const b = $('#go'); if (played >= 38) { setPlayed(0); shell(b.dataset.c); draw(); return; }
  b.disabled = true; let n = 0; const cur = document.querySelector('nav [aria-current]')?.textContent;
  const step = () => { b.innerHTML = `Matchday ${played + 1}: ${n} of 10 played<i style="width:${n * 10}%"></i>`; if (n++ < 10) setTimeout(step, 110); else { setPlayed(played + 1); shell(cur); draw(); $('#go').focus(); } }; step();
}
function fit() { const s = $('#stage'); s.style.transform = `translate(-50%,-50%) scale(${Math.min(innerWidth / 1920, innerHeight / 1080)})`; }
addEventListener('resize', fit);
function foot(hint) {
  $('#foot').innerHTML = `<span>Mockup. Sample results, not your career.</span><span class="key">Dashed outline: needs data or features the game does not have yet</span><span class="sp"></span><span>${hint}</span><label><input type="checkbox" id="mk">Show what needs new work</label>`;
  $('#mk').onchange = e => $('#stage').classList.toggle('marks', e.target.checked); fit();
}
