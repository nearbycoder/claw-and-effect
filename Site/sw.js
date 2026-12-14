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
