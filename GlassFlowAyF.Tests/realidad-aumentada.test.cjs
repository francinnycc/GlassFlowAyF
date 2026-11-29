const {test} = require('node:test');
const assert = require('node:assert/strict');
const vm = require('node:vm');
const fs = require('node:fs');
const path = require('node:path');
const code = fs.readFileSync(path.join(__dirname, '../GlassFlowAyF/wwwroot/js/realidad-aumentada.js'), 'utf8');
function setup(supported = true) {
 const events={}, calls=[], timers=[];
 function element(id) { return { disabled:true, value:'', textContent:'', addEventListener(type, fn) { events[id+':'+type]=fn; }, add() {}, replaceChildren() {} }; }
 const elements=Object.fromEntries(['ra-app','ra-viewer','ra-status','ra-start','ra-finish','ra-cancel','ra-material'].map(id=>['#'+id,element(id)]));
 const viewer=elements['#ra-viewer'];
 Object.assign(viewer, {loaded:true, availableVariants:['Negro mate','Blanco'],variantName:'Blanco',activateAR:async()=>{},dismissAR:async()=>{}});
 elements['#ra-app'].dataset={solicitud:'1',iniciar:'/iniciar',actualizar:'/actualizar'};
 elements['#ra-token input']={value:'token'};
 const context={document:{querySelector:id=>elements[id]},window:{isSecureContext:true,addEventListener:(type,fn)=>events[type]=fn},navigator:{xr:{isSessionSupported:async()=>supported},sendBeacon:(url,body)=>calls.push({url,values:Object.fromEntries(body)})},URLSearchParams,Option:function(){},customElements:{get:()=>true},setInterval:fn=>{timers.push(fn);return 1;},clearInterval:()=>{},setTimeout:()=>{},fetch:async(url,request)=>{calls.push({url,values:Object.fromEntries(request.body)});return {ok:true,status:url==='/iniciar'?200:204,json:async()=>({id:'session-id'})};}};
 vm.runInNewContext(code,context);
 return {elements,viewer,events,calls,timers};
}
test('Dispositivo incompatible conserva 3D y bloquea RA',async()=>{
 const t=setup(false);await t.events['ra-viewer:load']();
 assert.equal(t.elements['#ra-start'].disabled,true);assert.match(t.elements['#ra-status'].textContent,/no disponible/);assert.equal(t.calls.length,0);
});
test('Sin selección conserva el material; valor inválido no se aplica',async()=>{
 const t=setup();t.events['ra-material:change']();assert.equal(t.viewer.variantName,'Blanco');
 t.elements['#ra-material'].value='Inexistente';t.events['ra-material:change']();assert.equal(t.viewer.variantName,'Blanco');assert.match(t.elements['#ra-status'].textContent,/no está disponible/);
 t.elements['#ra-material'].value='Negro mate';t.events['ra-material:change']();assert.equal(t.viewer.variantName,'Negro mate');
});
test('No registra sesión si el permiso fue rechazado',async()=>{
 const t=setup();await t.events['ra-viewer:load']();t.viewer.activateAR=async()=>{throw Error('NotAllowedError');};
 await t.events['ra-start:click']();assert.equal(t.calls.length,0);assert.match(t.elements['#ra-status'].textContent,/permisos/);
});
test('Registra inicio real y finalización explícita',async()=>{
 const t=setup();await t.events['ra-viewer:ar-status']({detail:{status:'session-started'}});
 await t.events['ra-finish:click']();assert.equal(t.calls.length,2);assert.equal(t.calls[1].values.estado,'Completada');assert.equal(t.calls[1].values.__RequestVerificationToken,'token');
});
test('Cerrar WebXR sin finalizar registra interrupción',async()=>{
 const t=setup();await t.events['ra-viewer:ar-status']({detail:{status:'session-started'}});
 await t.events['ra-viewer:ar-status']({detail:{status:'not-presenting'}});assert.equal(t.calls[1].values.estado,'Interrumpida');
});
test('Abandonar página envía beacon autenticado',async()=>{
 const t=setup();await t.events['ra-viewer:ar-status']({detail:{status:'session-started'}});
 t.events.pagehide();assert.equal(t.calls[1].values.estado,'Interrumpida');assert.equal(t.calls[1].values.id,'session-id');
});
