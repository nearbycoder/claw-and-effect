const PREFIX = "nearbycoder-claw-and-effect-", CACHE = PREFIX + 'e63f2678312f15f4';
const FILES = ["Build/4d60d78ca3e0fb/Web.framework.js.unityweb", "Build/5ffd252a84703c/Web.data.unityweb", "Build/8168dfd1638c25/Web.loader.js", "Build/9268c81e95b809/Web.wasm.unityweb", "LilitaOne.ttf", "NunitoBlack.ttf", "NunitoBold.ttf", "OFL-Lilita.txt", "OFL.txt", "Pins.png", "Postcards.png", "arcade.css", "arcade.js", "icon-192.png", "icon-512.png", "index.html", "manifest.webmanifest", "release.js"];
/* The build script supplies CACHE and FILES for exactly this release. */
const SCOPE = self.registration.scope;
const keys = new Set(FILES.map(file => new URL(file, SCOPE).href));
const local = request => {
  const url = new URL(request.url);
  return request.mode === "navigate" && url.origin + url.pathname === SCOPE
    ? new URL("index.html", SCOPE).href : request.url;
};
self.addEventListener("install", event => {
  event.waitUntil((async () => {
    const cache = await caches.open(CACHE);
    try {
      await cache.addAll([...keys].map(url => new Request(url, {cache: "reload"})));
    } catch (error) {
      await caches.delete(CACHE);
      throw error;
    }
  })());
});
self.addEventListener("activate", event => {
  event.waitUntil((async () => {
    for (const name of await caches.keys()) {
      if (name.startsWith(PREFIX) && name !== CACHE) await caches.delete(name);
    }
    await self.clients.claim();
  })());
});
self.addEventListener("fetch", event => {
  if (event.request.method !== "GET") return;
  const key = local(event.request);
  if (keys.has(key)) {
    event.respondWith(caches.open(CACHE).then(async cache => (await cache.match(key)) || fetch(event.request)));
  }
});
