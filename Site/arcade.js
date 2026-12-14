"use strict";
(() => {
  const $ = (query) => document.querySelector(query);
  const canvas = $("#game");
  const curtain = $("#curtain");
  const meter = $("progress");
  const status = $("#status");
  const full = $("#full");
  const machine = $("#machine");
  const retry = $("#retry");
  const standalone = matchMedia("(display-mode: standalone)").matches || navigator.standalone;
  const base = "https://github.com/nearbycoder/claw-and-effect/releases/latest/download/Claw-And-Effect-";
  let player, failed = false;

  function focus() {
    canvas.focus({preventScroll: true});
  }
  function pause() {
    const blocked = !!$("dialog[open]") || document.hidden;
    if (player) player.SendMessage("Claw & Effect", "PageOverlay", blocked ? 1 : 0);
    if (!blocked) focus();
  }
  for (const link of document.querySelectorAll("[data-file]")) {
    link.href = base + link.dataset.file;
  }
  for (const button of document.querySelectorAll("[data-open]")) {
    button.addEventListener("click", () => {
      document.getElementById(button.dataset.open).showModal();
      pause();
    });
  }
  for (const dialog of document.querySelectorAll("dialog")) {
    dialog.addEventListener("click", (event) => {
      if (event.target.closest(".close, .close-dialog")) dialog.close();
      if (event.target !== dialog) return;
      const b = dialog.getBoundingClientRect();
      if (event.clientX < b.left || event.clientX > b.right || event.clientY < b.top || event.clientY > b.bottom) dialog.close();
    });
    dialog.addEventListener("close", pause);
  }
  document.addEventListener("visibilitychange", pause);
  window.addEventListener("pagehide", () => {
    if (player) player.SendMessage("Claw & Effect", "PageOverlay", 1);
  });
  window.addEventListener("pageshow", (event) => { if (event.persisted) pause(); });
  canvas.addEventListener("pointerdown", focus);
  canvas.addEventListener("contextmenu", (event) => event.preventDefault());
  canvas.addEventListener("keydown", (event) => {
    if (event.altKey || event.metaKey || event.ctrlKey) return;
    if (["Space", "ArrowUp", "ArrowDown", "ArrowLeft", "ArrowRight", "Tab"].includes(event.code)) event.preventDefault();
    if (event.code === "Escape" && !document.fullscreenElement) expand(false);
  });

  function expand(value) {
    document.body.classList.toggle("expanded", value);
    full.setAttribute("aria-pressed", value ? "true" : "false");
    focus();
  }
  full.addEventListener("click", async () => {
    if (machine.requestFullscreen) {
      try {
        await machine.requestFullscreen({navigationUI: "hide"});
        return;
      } catch (err) {
        console.info("Using edge-to-edge mode.", err);
      }
    }
    expand(true);
  });
  $("#leave").addEventListener("click", () => {
    if (document.fullscreenElement) document.exitFullscreen();
    else expand(false);
  });
  document.addEventListener("fullscreenchange", () => expand(!!document.fullscreenElement));
  if (standalone && matchMedia("(orientation: landscape)").matches) expand(true);

  function fail(info, reason) {
    if (failed) return;
    failed = true;
    console.error(info, reason);
    curtain.hidden = false;
    curtain.classList.remove("ready");
    meter.hidden = true;
    status.textContent = info;
    retry.hidden = false;
  }
  retry.addEventListener("click", () => location.reload());
  canvas.addEventListener("webglcontextlost", () => fail("The display went to sleep. Reload the game to resume your save."));
  function progress(value) {
    meter.value = value;
    if (failed) return;
    status.textContent = value < .08 ? "Winding up the claw…" :
      value < .89 ? "Filling the prize bin… " + Math.floor(value * 100) + "%" :
      "Fluffing 300 plushies…";
  }
  async function play() {
    if (!window.WebAssembly || !window.WebGL2RenderingContext) {
      fail("This game needs WebGL 2 and WebAssembly. Try a newer browser or a downloadable edition.");
      return;
    }
    const release = window.clawRelease;
    if (!release) {
      fail("Couldn’t find the game files. Check your connection and try again.");
      return;
    }
    const loader = document.createElement("script");
    loader.src = release.loaderUrl;
    loader.onerror = () => fail("Couldn’t load the game. Check your connection and try again.");
    loader.onload = async () => {
      try {
        const mobile = matchMedia("(pointer: coarse)").matches;
        const dpr = Math.min(window.devicePixelRatio || 1, mobile ? 1.65 : 2);
        const config = {
          dataUrl: release.dataUrl,
          frameworkUrl: release.frameworkUrl,
          codeUrl: release.codeUrl,
          streamingAssetsUrl:"StreamingAssets",
          companyName:"Nearby Coder",
          productName:"Claw _ Effect",
          productVersion:release.version,
          devicePixelRatio: Math.max(.85, Math.min(dpr, 2300 / Math.max(1, canvas.clientWidth))),
          autoSyncPersistentDataPath: true,
          showBanner: (message, type) => {
            if (type === "error") fail("Couldn’t open the cabinet. Try reloading the page or downloading the game.", message);
            else console.warn(message);
          }
        };
        player = await createUnityInstance(canvas, config, progress);
        if (failed) return;
        pause();
        requestAnimationFrame(() => requestAnimationFrame(() => curtain.classList.add("ready")));
        setTimeout(() => { if (!failed) curtain.hidden = true; }, 500);
      } catch (err) {
        fail("The cabinet stopped loading. Try a fresh tab, or the downloadable game.", err);
      }
    };
    document.head.append(loader);
  }
  async function offlineOption() {
    if (!("serviceWorker" in navigator) || !("caches" in window) || !window.clawRelease) return;
    const scope = new URL("./", document.baseURI).href;
    const button = $("#cache-game");
    const note = $("#offline-status");
    const prefix = window.clawRelease.prefix;
    let registration = await navigator.serviceWorker.getRegistration(scope);
    if (registration && registration.scope !== scope) registration = null;
    if (registration?.active && registration.active.scriptURL !== scope + "sw.js") return;
    function label() {
      const saved = !!registration?.active;
      button.textContent = saved ? "Remove offline copy" : "Save for offline play";
      note.textContent = saved ? "Saved here. Your progress is stored separately." :
        window.clawRelease.size + " MB on this device";
    }
    label();
    $("#offline").hidden = false;
    button.addEventListener("click", async () => {
      button.disabled = true;
      try {
        if (registration?.active) {
          await registration.unregister();
          for (const key of await caches.keys()) if (key.startsWith(prefix)) await caches.delete(key);
          registration = null;
        } else {
          note.textContent = "Saving game files…";
          const pending = await navigator.serviceWorker.register("sw.js", {scope, updateViaCache:"none"});
          const worker = pending.installing || pending.waiting || pending.active;
          await new Promise((resolve, reject) => {
            function changed() {
              if (worker.state === "activated") resolve();
              else if (worker.state === "redundant") reject(new Error("Offline install did not finish."));
            }
            worker.addEventListener("statechange", changed);
            changed();
          });
          registration = pending;
        }
        label();
      } catch (err) {
        console.warn(err);
        note.textContent = "Couldn’t update the offline copy. Check your connection and free space.";
      } finally {
        button.disabled = false;
      }
    });
  }
  offlineOption().catch(error => console.info("Playing online.", error));
  play();
})();
