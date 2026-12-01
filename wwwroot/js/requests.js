(() => {
    const headers = { 'X-Requested-With': 'fetch' };
    const pending = new WeakSet();
    function message(container, text) {
        let box = container.querySelector('[data-request-message]');
        if (!box) { box = document.createElement('p'); box.dataset.requestMessage = ''; box.setAttribute('role', 'status'); container.prepend(box); }
        box.textContent = text;
    }
    async function refresh(url) {
        const response = await fetch(url, { headers: { ...headers, 'X-MoneyUp-Fragment': '1' } });
        if (!response.ok) throw new Error(response.status === 401 ? 'Tu sesión venció. Volvé a iniciar sesión.' : 'No pudimos actualizar la pantalla.');
        const html = await response.text();
        const content = document.querySelector('#moneyup-content');
        document.querySelectorAll('dialog[open]').forEach(d => d.close());
        document.body.style.overflow = '';
        const replacement = document.createElement('div');
        replacement.id = 'moneyup-content';
        replacement.innerHTML = html;
        content.replaceWith(replacement);
        history.replaceState(null, '', url);
        window.MoneyUpInit?.();
    }
    document.addEventListener('submit', async event => {
        const form = event.target;
        if (!(form instanceof HTMLFormElement)) return;
        event.preventDefault();
        if (pending.has(form)) return;
        pending.add(form);
        const buttons = [...form.querySelectorAll('[type=submit]')];
        const body = new FormData(form);
        const action = event.submitter?.getAttribute('formaction') || form.action;
        buttons.forEach(b => b.disabled = true);
        form.querySelectorAll('[data-server-error]').forEach(e => e.remove());
        form.querySelectorAll('[aria-invalid=true]').forEach(e => e.setAttribute('aria-invalid', 'false'));
        try {
            if (form.method.toLowerCase() === 'get') {
                await refresh(action + '?' + new URLSearchParams(body));
                return;
            }
            const response = await fetch(action, { method: 'POST', headers, body });
            const type = response.headers.get('content-type') || '';
            const result = type.includes('json') ? await response.json() : {};
            if (!response.ok) {
                for (const [name, errors] of Object.entries(result.errores || {})) {
                    const input = form.elements.namedItem(name);
                    if (input instanceof HTMLElement) {
                        input.setAttribute('aria-invalid', 'true');
                        const error = document.createElement('span'); error.dataset.serverError = ''; error.className = 'field-validation-error';
                        error.textContent = errors.join(' '); input.after(error);
                    }
                }
                form.querySelector('[aria-invalid=true]')?.focus();
                throw new Error(result.mensaje || (response.status === 401 ? 'Tu sesión venció. Volvé a iniciar sesión.' : 'No se pudo enviar el formulario. Recargá la página e intentá nuevamente.'));
            }
            if (result.navigateUrl) { window.location.assign(result.navigateUrl); return; }
            if (document.querySelector('#moneyup-content')) {
                try { await refresh(result.refreshUrl || window.location.href); }
                catch { form.closest('dialog')?.close(); message(document.querySelector('#moneyup-content'), 'La operación se guardó, pero no pudimos actualizar la pantalla. Recargala antes de repetir la operación.'); return; }
                message(document.querySelector('#moneyup-content'), result.mensaje || 'Operación completada.');
            } else message(form, result.mensaje || 'Operación completada.');
        } catch (error) { message(form, error.message); }
        finally { pending.delete(form); buttons.forEach(b => b.disabled = false); }
    });
    document.addEventListener('click', async event => {
        const link = event.target.closest('.paginacionControles a, .enlaceReset, .metasTab');
        if (!link || event.ctrlKey || event.metaKey || event.shiftKey) return;
        event.preventDefault();
        try { await refresh(link.href); } catch (error) { message(document.querySelector('#moneyup-content'), error.message); }
    });
})();
