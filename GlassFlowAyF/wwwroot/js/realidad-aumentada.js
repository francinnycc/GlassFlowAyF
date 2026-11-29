(() => {
 'use strict';
 const app = document.querySelector('#ra-app');
 if (!app) return;
 const viewer = document.querySelector('#ra-viewer'), status = document.querySelector('#ra-status');
 const start = document.querySelector('#ra-start'), finish = document.querySelector('#ra-finish');
 const cancel = document.querySelector('#ra-cancel'), material = document.querySelector('#ra-material');
 const token = document.querySelector('#ra-token input').value;
 let session = null, pending = null, inAR = false, busy = false, supported = false, heartbeat;
 const say = text => { status.textContent = text; };
 const body = values => new URLSearchParams({ __RequestVerificationToken: token, ...values });
 async function post(url, values) {
   const response = await fetch(url, { method: 'POST', body: body(values), credentials: 'same-origin', keepalive: true });
   if (!response.ok) throw new Error('No se pudo guardar la sesión. Compruebe su conexión e intente nuevamente.');
   return response.status === 204 ? null : response.json();
 }
 function controls() {
   start.disabled = busy || inAR || !!session || !supported || !viewer.loaded;
   finish.disabled = busy || !session;
   cancel.disabled = busy || !session;
 }
 async function end(estado) {
   if (busy) return;
   busy = true; controls();
   try {
     if (pending) await pending;
     if (session) await post(app.dataset.actualizar, { id: session, estado, variante: viewer.variantName || '' });
     session = null; clearInterval(heartbeat);
     await viewer.dismissAR();
     say(estado === 'Completada' ? 'Sesión completada y guardada.' : 'Sesión interrumpida y guardada.');
   } catch (error) { say(error.message); }
   finally { busy = false; controls(); }
 }
 viewer.addEventListener('load', async () => {
   material.replaceChildren(new Option('Mantener configuración actual', ''));
   for (const name of viewer.availableVariants) material.add(new Option(name, name));
   material.disabled = viewer.availableVariants.length === 0;
   try { supported = !!(window.isSecureContext && navigator.xr && await navigator.xr.isSessionSupported('immersive-ar')); }
   catch { supported = false; }
   say(supported ? 'Modelo listo. Seleccione un acabado y vea la propuesta en su espacio.' : 'Realidad aumentada no disponible en este dispositivo o navegador. Puede explorar el modelo en 3D.');
   controls();
 });
 viewer.addEventListener('error', () => { supported = false; controls(); say('No se pudo cargar el modelo 3D. Intente nuevamente más tarde.'); });
 material.addEventListener('change', () => {
   if (!material.value) return;
   if (!viewer.availableVariants.includes(material.value)) { say('Este material no está disponible para el producto. Seleccione otra opción.'); return; }
   viewer.variantName = material.value;
 });
 start.addEventListener('click', async () => {
   if (!supported || busy || session) return;
   busy = true; controls();
   try {
     await viewer.activateAR();
   } catch { say('No se pudo iniciar la realidad aumentada. Habilite el acceso a la cámara y los permisos de realidad aumentada del navegador e intente de nuevo.'); }
   finally { busy = false; controls(); }
 });
 viewer.addEventListener('ar-status', async event => {
   const state = event.detail.status;
   if (state === 'session-started') {
     inAR = true;
     pending = post(app.dataset.iniciar, { solicitudId: app.dataset.solicitud })
       .then(result => {
         session = result.id;
         heartbeat = setInterval(() => {
           if (session && !busy) post(app.dataset.actualizar, { id: session, estado: 'Activa', variante: viewer.variantName || '' }).catch(error => say(error.message));
         }, 30000);
       });
     try { await pending; say('Mueva el dispositivo para detectar una superficie y colocar el producto.'); }
     catch (error) { say(error.message); await viewer.dismissAR(); }
     finally { pending = null; controls(); }
   }
   if (state === 'object-placed') say('Producto colocado. Puede moverlo, girarlo y comparar acabados.');
   if (state === 'not-presenting') {
     inAR = false;
     if (!busy && (session || pending)) await end('Interrumpida');
     controls();
   }
   if (state === 'failed') {
     inAR = false;
     if (!busy && session) await end('Interrumpida');
     say('No se pudo iniciar la visualización. Habilite los permisos de cámara y realidad aumentada y vuelva a intentarlo.');
     controls();
   }
 });
 finish.addEventListener('click', () => end('Completada'));
 cancel.addEventListener('click', () => end('Interrumpida'));
 window.addEventListener('pagehide', () => {
   if (session) navigator.sendBeacon(app.dataset.actualizar, body({ id: session, estado: 'Interrumpida', variante: viewer.variantName || '' }));
 });
 setTimeout(() => { if (!customElements.get('model-viewer')) say('No se pudo descargar el visor 3D. Compruebe su conexión y recargue la página.'); }, 15000);
})();
