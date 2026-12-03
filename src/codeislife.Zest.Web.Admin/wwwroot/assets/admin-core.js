const te=["Text","TextArea","Email","Number","Checkbox","Select"];function K(){return`f-${Math.random().toString(36).slice(2,10)}`}function G(e){return{uid:K(),key:e.key??"",title:e.title??""}}function ae(e){return{uid:K(),key:`adim-${e}`,title:`Adım ${e}`}}function J(e){return{uid:K(),key:e.key??"",label:e.label??"",fieldType:e.fieldType||"Text",required:!!e.required,placeholder:e.placeholder??"",optionsText:(e.options??[]).join(" | "),stepKey:e.stepKey??"",visibleWhenFieldKey:e.visibleWhenFieldKey??"",visibleWhenEquals:e.visibleWhenEquals??""}}function V(e){return{uid:K(),key:`alan-${e}`,label:`Alan ${e}`,fieldType:"Text",required:!1,placeholder:"",optionsText:"",stepKey:"",visibleWhenFieldKey:"",visibleWhenEquals:""}}function se(e){const t=JSON.parse(e);if(!(t!=null&&t.id)||!Array.isArray(t.fields))throw new Error("Form builder başlangıç verisi geçersiz.");return t}function x(e){return Array.from(e.querySelectorAll("[data-step-row]")).map(t=>{var a,s;return{uid:t.dataset.uid??K(),key:((a=t.querySelector('[data-step="key"]'))==null?void 0:a.value.trim())??"",title:((s=t.querySelector('[data-step="title"]'))==null?void 0:s.value.trim())??""}})}function T(e){return Array.from(e.querySelectorAll("[data-field-row]")).map(t=>{var a,s,i,n,c,r,l,u,p;return{uid:t.dataset.uid??K(),key:((a=t.querySelector('[data-field="key"]'))==null?void 0:a.value.trim())??"",label:((s=t.querySelector('[data-field="label"]'))==null?void 0:s.value.trim())??"",fieldType:((i=t.querySelector('[data-field="fieldType"]'))==null?void 0:i.value)??"Text",required:((n=t.querySelector('[data-field="required"]'))==null?void 0:n.checked)??!1,placeholder:((c=t.querySelector('[data-field="placeholder"]'))==null?void 0:c.value.trim())??"",optionsText:((r=t.querySelector('[data-field="options"]'))==null?void 0:r.value.trim())??"",stepKey:((l=t.querySelector('[data-field="stepKey"]'))==null?void 0:l.value.trim())??"",visibleWhenFieldKey:((u=t.querySelector('[data-field="visibleWhenFieldKey"]'))==null?void 0:u.value.trim())??"",visibleWhenEquals:((p=t.querySelector('[data-field="visibleWhenEquals"]'))==null?void 0:p.value.trim())??""}})}function ne(e){return e.map((t,a)=>({key:t.key,title:t.title,sortOrder:a+1}))}function ie(e){return e.map((t,a)=>{const s=t.fieldType==="Select"?t.optionsText.split("|").map(i=>i.trim()).filter(Boolean):[];return{key:t.key,label:t.label,fieldType:t.fieldType,required:t.required,placeholder:t.placeholder||null,options:s,sortOrder:a+1,stepKey:t.stepKey||null,visibleWhenFieldKey:t.visibleWhenFieldKey||null,visibleWhenEquals:t.visibleWhenEquals||null}})}function le(e){const t=document.createElement("article");return t.className="zest-forms-builder-row zest-forms-builder-step-row",t.dataset.stepRow="true",t.dataset.uid=e.uid,t.innerHTML=`
    <div class="zest-forms-builder-row-grid">
      <label class="zest-field">
        <span>Adım key</span>
        <input type="text" data-step="key" value="${h(e.key)}" required />
      </label>
      <label class="zest-field">
        <span>Başlık</span>
        <input type="text" data-step="title" value="${h(e.title)}" required />
      </label>
    </div>
    <div class="zest-forms-builder-row-actions">
      <button type="button" class="zest-btn" data-action="move-step-up" title="Yukarı">↑</button>
      <button type="button" class="zest-btn" data-action="move-step-down" title="Aşağı">↓</button>
      <button type="button" class="zest-btn zest-btn-danger" data-action="remove-step">Kaldır</button>
    </div>
  `,t}function re(e,t){const a=['<option value="">(tek / ilk adım)</option>'];for(const s of e)s.key&&a.push(`<option value="${h(s.key)}" ${t===s.key?"selected":""}>${h(s.title||s.key)}</option>`);return a.join("")}function oe(e,t,a){const s=['<option value="">(her zaman görünür)</option>'];for(const i of e)i.uid===t||!i.key||s.push(`<option value="${h(i.key)}" ${a===i.key?"selected":""}>${h(i.label||i.key)}</option>`);return s.join("")}function de(e,t,a){const s=document.createElement("article");s.className="zest-forms-builder-row",s.dataset.fieldRow="true",s.dataset.uid=e.uid;const i=te.map(n=>`<option value="${n}" ${e.fieldType===n?"selected":""}>${n}</option>`).join("");return s.innerHTML=`
    <div class="zest-forms-builder-row-grid">
      <label class="zest-field">
        <span>Key</span>
        <input type="text" data-field="key" value="${h(e.key)}" required />
      </label>
      <label class="zest-field">
        <span>Etiket</span>
        <input type="text" data-field="label" value="${h(e.label)}" required />
      </label>
      <label class="zest-field">
        <span>Tip</span>
        <select data-field="fieldType">${i}</select>
      </label>
      <label class="zest-field zest-field-check zest-forms-builder-required">
        <input type="checkbox" data-field="required" ${e.required?"checked":""} />
        <span>Zorunlu</span>
      </label>
      <label class="zest-field">
        <span>Placeholder</span>
        <input type="text" data-field="placeholder" value="${h(e.placeholder)}" />
      </label>
      <label class="zest-field zest-forms-builder-options">
        <span>Seçenekler (Select: a | b)</span>
        <input type="text" data-field="options" value="${h(e.optionsText)}" placeholder="Satış | Destek" />
      </label>
      <label class="zest-field">
        <span>Adım</span>
        <select data-field="stepKey">${re(t,e.stepKey)}</select>
      </label>
      <label class="zest-field">
        <span>Göster eğer alan</span>
        <select data-field="visibleWhenFieldKey">${oe(a,e.uid,e.visibleWhenFieldKey)}</select>
      </label>
      <label class="zest-field">
        <span>Eşitse (boş = dolu/truthy)</span>
        <input type="text" data-field="visibleWhenEquals" value="${h(e.visibleWhenEquals)}" placeholder="evet / true / Destek" />
      </label>
    </div>
    <div class="zest-forms-builder-row-actions">
      <button type="button" class="zest-btn" data-action="move-up" title="Yukarı">↑</button>
      <button type="button" class="zest-btn" data-action="move-down" title="Aşağı">↓</button>
      <button type="button" class="zest-btn zest-btn-danger" data-action="remove">Kaldır</button>
    </div>
  `,Q(s),s}function Q(e){var s;const t=((s=e.querySelector('[data-field="fieldType"]'))==null?void 0:s.value)??"Text",a=e.querySelector(".zest-forms-builder-options");a&&(a.hidden=t!=="Select")}function h(e){return e.replaceAll("&","&amp;").replaceAll('"',"&quot;").replaceAll("<","&lt;").replaceAll(">","&gt;")}function y(e,t,a="info"){e&&(e.textContent=t,e.className="zest-forms-builder-status",a==="ok"&&e.classList.add("zest-flash","zest-flash-ok"),a==="error"&&e.classList.add("zest-flash","zest-flash-error"))}async function ce(e,t,a){const s=await fetch(`${e}/${t}`,{method:"PUT",headers:{Accept:"application/json","Content-Type":"application/json"},credentials:"same-origin",body:JSON.stringify(a)});if(s.status===403)throw new Error("Yayınlama yetkisi yok (edit ≠ publish).");if(!s.ok){let i=`Kayıt başarısız (${s.status})`;try{const n=await s.json();n!=null&&n.error&&(i=n.error)}catch{}throw new Error(i)}return await s.json()}function ue(e){var D;const t=e.getAttribute("data-form-id"),a=e.getAttribute("data-api-base")||"/admin/api/forms",s=e.getAttribute("data-can-publish")==="true",i=e.querySelector("[data-zest-form-initial]"),n=e.querySelector("[data-zest-form-builder-app]"),c=e.querySelector("[data-zest-form-builder-ssr]");if(!t||!i||!n)return;let r;try{r=se(((D=i.textContent)==null?void 0:D.trim())||"{}")}catch(q){console.error(q);return}c&&(c.hidden=!0),n.hidden=!1;const l=(r.steps??[]).map(G),u=r.fields.map(J);u.length===0&&u.push(V(1)),n.innerHTML=`
    <h2 class="zest-forms-section-title">Form düzenle</h2>
    <div class="zest-forms-grid zest-forms-builder-meta">
      <label class="zest-field">
        <span>Ad</span>
        <input type="text" data-meta="name" value="${h(r.name)}" required />
      </label>
      <label class="zest-field">
        <span>Slug</span>
        <input type="text" data-meta="slug" value="${h(r.slug)}" />
      </label>
      <label class="zest-field zest-field-wide">
        <span>Açıklama</span>
        <input type="text" data-meta="description" value="${h(r.description??"")}" />
      </label>
      ${s?`<label class="zest-field zest-field-check">
              <input type="checkbox" data-meta="publish" ${r.isPublished?"checked":""} />
              <span>Yayınla (Public submit açık)</span>
            </label>`:`<p class="zest-meta zest-field-wide" data-meta="publish-note">
              Yayın durumu: ${r.isPublished?"yayında":"taslak"} — değiştirme yetkisi yok (edit ≠ publish).
            </p>`}
    </div>
    <div class="zest-forms-builder-fields-head">
      <h3 class="zest-forms-section-title">Adımlar</h3>
      <button type="button" class="zest-btn" data-action="add-step">Adım ekle</button>
    </div>
    <p class="zest-meta zest-forms-builder-hint">Boş bırakılırsa tek adımlı form. Alanlar adım key ile bağlanır.</p>
    <div class="zest-forms-builder-list" data-step-list></div>
    <div class="zest-forms-builder-fields-head">
      <h3 class="zest-forms-section-title">Alanlar</h3>
      <button type="button" class="zest-btn" data-action="add-field">Alan ekle</button>
    </div>
    <p class="zest-meta zest-forms-builder-hint">Koşul: seçilen alan eşleşince (veya dolu/truthy) bu alan görünür; zorunluluk yalnızca görünürken uygulanır.</p>
    <div class="zest-forms-builder-list" data-field-list></div>
    <div class="zest-forms-builder-footer">
      <button type="button" class="zest-btn zest-btn-primary" data-action="save">Kaydet</button>
      <p class="zest-forms-builder-status" data-status aria-live="polite"></p>
    </div>
  `;const p=n.querySelector("[data-step-list]"),b=n.querySelector("[data-field-list]"),m=n.querySelector("[data-status]");if(!p||!b)return;const z=(q,f)=>{p.replaceChildren(...q.map(le)),b.replaceChildren(...f.map(k=>de(k,q,f)))};z(l,u),n.addEventListener("change",q=>{const f=q.target;if(!(f instanceof HTMLElement))return;const k=f.closest("[data-field-row]");k&&f.matches('[data-field="fieldType"]')&&Q(k)}),n.addEventListener("focusout",q=>{const f=q.target;f instanceof HTMLElement&&(f.matches('[data-step="key"]')||f.matches('[data-step="title"]')||f.matches('[data-field="key"]')||f.matches('[data-field="label"]'))&&z(x(p),T(b))}),n.addEventListener("click",q=>{const f=q.target;if(!(f instanceof HTMLElement))return;const k=f.closest("[data-action]");if(!k)return;const E=k.getAttribute("data-action");if(E==="add-step"){const o=x(p);o.push(ae(o.length+1)),z(o,T(b)),y(m,"Yeni adım eklendi — alanlara bağlayıp kaydedin.","info");return}if(E==="add-field"){const o=T(b);o.push(V(o.length+1)),z(x(p),o),y(m,"Yeni alan eklendi — kaydetmeyi unutmayın.","info");return}const P=k.closest("[data-step-row]");if(P){const o=x(p),g=o.findIndex(S=>S.uid===P.dataset.uid);if(g<0)return;if(E==="remove-step"){const S=o[g];o.splice(g,1);const A=T(b).map(F=>F.stepKey===S.key?{...F,stepKey:""}:F);z(o,A),y(m,"Adım kaldırıldı — kaydetmeyi unutmayın.","info");return}if(E==="move-step-up"&&g>0){const[S]=o.splice(g,1);o.splice(g-1,0,S),z(o,T(b));return}if(E==="move-step-down"&&g<o.length-1){const[S]=o.splice(g,1);o.splice(g+1,0,S),z(o,T(b))}return}const M=k.closest("[data-field-row]");if(!M){E==="save"&&(async()=>{var Y,I,O;const o=((Y=n.querySelector('[data-meta="name"]'))==null?void 0:Y.value.trim())??"",g=((I=n.querySelector('[data-meta="slug"]'))==null?void 0:I.value.trim())??"",S=((O=n.querySelector('[data-meta="description"]'))==null?void 0:O.value.trim())||null,A=n.querySelector('[data-meta="publish"]'),F=s?!!(A!=null&&A.checked):null,N=ne(x(p)),C=ie(T(b));if(!o){y(m,"Form adı gerekli.","error");return}if(C.length===0){y(m,"En az bir alan gerekli.","error");return}if(N.some(d=>!d.key||!d.title)){y(m,"Her adımın key ve başlığı dolu olmalı.","error");return}if(C.some(d=>!d.key||!d.label)){y(m,"Her alanın key ve etiketi dolu olmalı.","error");return}if(C.some(d=>{var $;return d.fieldType==="Select"&&((($=d.options)==null?void 0:$.length)??0)===0})){y(m,"Select alanları için en az bir seçenek girin.","error");return}if(N.length===0&&C.some(d=>d.stepKey)){y(m,"Adım yokken alanlara adım bağlanamaz.","error");return}const ee=new Set(N.map(d=>d.key));if(C.some(d=>d.stepKey&&!ee.has(d.stepKey))){y(m,"Alan bilinmeyen bir adıma bağlı.","error");return}k.setAttribute("disabled","true"),y(m,"Kaydediliyor…","info");try{const d=await ce(a,t,{name:o,slug:g,description:S,publish:F,steps:N,fields:C});z((d.steps??[]).map(G),d.fields.map(J));const $=n.querySelector('[data-meta="name"]'),j=n.querySelector('[data-meta="slug"]'),H=n.querySelector('[data-meta="description"]');$&&($.value=d.name),j&&(j.value=d.slug),H&&(H.value=d.description??""),A&&(A.checked=d.isPublished);const U=n.querySelector('[data-meta="publish-note"]');U&&(U.textContent=`Yayın durumu: ${d.isPublished?"yayında":"taslak"} — değiştirme yetkisi yok (edit ≠ publish).`);const R=document.querySelector(".zest-header-title");R&&(R.textContent=d.name),y(m,"Form kaydedildi.","ok")}catch(d){const $=d instanceof Error?d.message:"Kayıt başarısız.";y(m,$,"error")}finally{k.removeAttribute("disabled")}})();return}const v=T(b),w=v.findIndex(o=>o.uid===M.dataset.uid);if(!(w<0)){if(E==="remove"){if(v.length<=1){y(m,"En az bir alan kalmalı.","error");return}v.splice(w,1),z(x(p),v),y(m,"Alan kaldırıldı — kaydetmeyi unutmayın.","info");return}if(E==="move-up"&&w>0){const[o]=v.splice(w,1);v.splice(w-1,0,o),z(x(p),v);return}if(E==="move-down"&&w<v.length-1){const[o]=v.splice(w,1);v.splice(w+1,0,o),z(x(p),v)}}})}function pe(){document.querySelectorAll("[data-zest-form-builder]").forEach(ue)}const L="/admin/api/media";function me(e){return e<1024?`${e} B`:e<1024*1024?`${(e/1024).toFixed(1)} KB`:`${(e/(1024*1024)).toFixed(1)} MB`}function Z(e){return e.toLowerCase().startsWith("image/")}async function B(){const e=await fetch(L,{headers:{Accept:"application/json"}});if(!e.ok)throw new Error(`Medya listesi alınamadı (${e.status})`);return await e.json()}function X(e,{selectable:t=!1}={}){const a=document.createElement("li");a.className="zest-media-card",a.dataset.mediaId=e.id,a.dataset.mediaName=e.fileName,a.dataset.mediaType=e.contentType,a.dataset.mediaUrl=e.contentUrl;const s=e.thumbUrl||e.contentUrl;a.dataset.mediaThumb=s;const i=document.createElement("div");if(i.className="zest-media-thumb",Z(e.contentType)){const l=document.createElement("img");l.src=s,l.alt=e.altText||e.fileName,l.loading="lazy",i.appendChild(l)}else{const l=document.createElement("span");l.className="zest-media-file-icon",l.setAttribute("aria-hidden","true"),l.textContent="DOC",i.appendChild(l)}const n=document.createElement("div");n.className="zest-media-meta";const c=document.createElement("strong");c.className="zest-media-name",c.textContent=e.fileName;const r=document.createElement("span");if(r.className="zest-media-size",r.textContent=me(e.sizeBytes),n.append(c,r),a.append(i,n),t)a.tabIndex=0,a.classList.add("is-selectable");else{if(Z(e.contentType)){const u=document.createElement("button");u.type="button",u.className="zest-btn zest-media-regenerate",u.dataset.zestMediaRegenerate=e.id,u.title="WebP varyantlarını yenile",u.textContent="Yenile",a.appendChild(u)}const l=document.createElement("button");l.type="button",l.className="zest-btn zest-btn-danger zest-media-delete",l.dataset.zestMediaDelete=e.id,l.textContent="Sil",a.appendChild(l)}return a}function W(e){const t=document.querySelector("[data-zest-media-grid]");if(t){if(t.replaceChildren(),e.length===0){const a=document.createElement("li");a.className="zest-media-empty",a.dataset.zestMediaEmpty="",a.textContent="Henüz medya yok. Bir dosya yükleyin.",t.appendChild(a);return}for(const a of e)t.appendChild(X(a))}}async function fe(e){var r;const t=e.querySelector('input[type="file"]'),a=(r=t==null?void 0:t.files)==null?void 0:r[0];if(!a)return;const s=new FormData;s.append("file",a);const i=e.querySelector('input[name="altText"]');i!=null&&i.value&&s.append("altText",i.value);const n=await fetch(L,{method:"POST",body:s});if(!n.ok)throw new Error(`Yükleme başarısız (${n.status})`);e.reset();const c=await B();W(c)}async function ye(e){const t=await fetch(`${L}/${e}`,{method:"DELETE"});if(!t.ok&&t.status!==404)throw new Error(`Silme başarısız (${t.status})`);const a=await B();W(a)}async function be(e,t=!0){const s=await fetch(`${L}/${e}/regenerate${t?"?force=true":""}`,{method:"POST"});if(!s.ok)throw new Error(`Varyant yenileme başarısız (${s.status})`);const i=await B();W(i)}async function he(e){const t=document.querySelector("[data-zest-media-dialog]"),a=document.querySelector("[data-zest-media-dialog-body]");if(!t||!a)return;const s=e.getAttribute("data-zest-media-picker-for"),i=s?document.getElementById(s):document.querySelector("[data-zest-media-picker-target]");a.replaceChildren();const n=document.createElement("p");n.className="zest-meta",n.textContent="Yükleniyor…",a.appendChild(n),t.showModal();try{const c=await B();if(a.replaceChildren(),c.length===0){const l=document.createElement("p");l.className="zest-meta",l.textContent="Kütüphanede medya yok.",a.appendChild(l);return}const r=document.createElement("ul");r.className="zest-media-grid zest-media-grid-picker";for(const l of c){const u=X(l,{selectable:!0}),p=()=>{i instanceof HTMLInputElement?i.value=l.id:i&&(i.textContent=l.id),i==null||i.dispatchEvent(new CustomEvent("zest:media-selected",{bubbles:!0,detail:l})),t.close("ok")};u.addEventListener("click",p),u.addEventListener("keydown",b=>{(b.key==="Enter"||b.key===" ")&&(b.preventDefault(),p())}),r.appendChild(u)}a.appendChild(r)}catch(c){a.replaceChildren();const r=document.createElement("p");r.className="zest-meta",r.textContent=c instanceof Error?c.message:"Picker açılamadı.",a.appendChild(r)}}function ze(){const e=document.querySelector("[data-zest-media-library]");if(!e)return;const t=e.querySelector("[data-zest-media-upload]");t==null||t.addEventListener("submit",a=>{a.preventDefault(),fe(t).catch(s=>{console.error(s),window.alert(s instanceof Error?s.message:"Yükleme başarısız")})}),e.addEventListener("click",a=>{const s=a.target;if(!(s instanceof Element))return;const i=s.closest("[data-zest-media-regenerate]");if(i){const r=i.getAttribute("data-zest-media-regenerate");if(!r)return;be(r,!0).catch(l=>{console.error(l),window.alert(l instanceof Error?l.message:"Yenileme başarısız")});return}const n=s.closest("[data-zest-media-delete]");if(n){const r=n.getAttribute("data-zest-media-delete");if(!r||!window.confirm("Bu medyayı silmek istiyor musunuz?"))return;ye(r).catch(l=>{console.error(l),window.alert(l instanceof Error?l.message:"Silme başarısız")});return}const c=s.closest("[data-zest-media-picker]");c&&he(c)})}const _=document.querySelector(".zest-admin");_&&_.setAttribute("data-zest-admin-ready","true");ze();pe();
