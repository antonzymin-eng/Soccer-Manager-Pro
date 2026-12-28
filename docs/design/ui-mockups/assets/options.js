// Created: December 25, 2026. Purpose: Options and Exit game dialogs shared by the Main Menu and career mockups. Not client code.
(() => {
  const css = document.createElement('style');
  css.textContent = `.dlg{width:520px;max-width:calc(100vw - 32px);padding:0;color:var(--ink-1);background:var(--bg-3);border:1px solid var(--line-3);border-radius:var(--r-3);box-shadow:var(--shadow-3);font:15px var(--font-body)}
.dlg::backdrop{background:rgba(3,10,18,.7)}.dlg h2{font-family:var(--font-display);font-size:24px;margin:0;padding:20px 24px 12px}.dlg p{margin:0;padding:0 24px 20px;color:var(--ink-2);line-height:1.5}
.dlg label{display:flex;justify-content:space-between;align-items:center;gap:20px;min-height:54px;padding:0 24px;border-top:1px solid var(--line-2)}
.dlg select{font:inherit;color:inherit;background:var(--bg-1);border:1px solid var(--line-3);border-radius:var(--r-2);height:36px;padding:0 10px}.dlg input{width:20px;height:20px;accent-color:var(--brand-500)}
.dlg footer{display:flex;justify-content:flex-end;align-items:center;gap:10px;padding:16px 24px;border-top:1px solid var(--line-2)}.dlg footer span{margin-right:auto;color:var(--ink-3);font-size:13px}
.dlg button{font:inherit;font-weight:500;height:40px;padding:0 18px;color:inherit;background:var(--bg-4);border:1px solid var(--line-3);border-radius:var(--r-2);cursor:pointer}.dlg button.go{background:var(--brand-500);border-color:var(--brand-400);color:#fff}
.dlg :focus-visible{outline:3px solid var(--accent-400);outline-offset:2px}`;
  document.head.append(css);
  const open = html => {
    const back = document.activeElement, d = document.createElement('dialog'); d.className = 'dlg'; d.innerHTML = html;
    d.setAttribute('aria-labelledby', 'dlg-h'); document.body.append(d); d.onclose = () => { d.remove(); if (back && back.isConnected) back.focus(); }; d.showModal(); return d;
  };
  window.openOptions = () => open(`<h2 id="dlg-h">Options</h2><form method="dialog"><label>Full screen<input type="checkbox" checked></label>
    <label>Text size<select>${[100, 125, 150, 175, 200].map(v => `<option>${v}%</option>`).join('')}</select></label>
    <label>High contrast<input type="checkbox"></label><label>Colour-blind-safe colours<input type="checkbox"></label>
    <footer><span>Mockup: these change nothing yet</span><button class="go">Done</button></footer></form>`);
  window.openExit = note => { const d = open(`<h2 id="dlg-h">Exit game?</h2><p>${note || 'The game will close.'}</p><form method="dialog"><footer><button>Cancel</button><button class="go" type="button">Exit game</button></footer></form>`);
    d.querySelector('.go').onclick = () => { d.querySelector('p').textContent = 'Mockup: the game would close here.'; d.querySelector('.go').remove(); d.querySelector('button').textContent = 'Close'; d.querySelector('button').focus(); }; };
})();
