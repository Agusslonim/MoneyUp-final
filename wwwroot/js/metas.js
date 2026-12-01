window.MoneyUpInit = () => {

        (() => {
            const trigger = document.querySelector("[data-open-meta-modal]");
            const dialog = document.getElementById("nueva-meta-modal");
            const form = dialog?.querySelector(".metasFormularioObjetivo");
            const closeButtons = dialog ? dialog.querySelectorAll("[data-close-meta-modal]") : [];
            const submitButton = form?.querySelector("button[type='submit']");
            const focusableSelector = [
                "button:not([disabled])",
                "input:not([disabled])",
                "select:not([disabled])",
                "textarea:not([disabled])",
                "[tabindex]:not([tabindex='-1'])"
            ].join(", ");

            const resetForm = () => {
                if (!form) return;
                form.reset();
                form.querySelectorAll("[data-request-message], [data-server-error]").forEach(e => e.remove());
                const nameInput = form.querySelector("#NombreMeta");
                if (nameInput) nameInput.value = "";
                const objectiveInput = form.querySelector("#MontoObjetivo");
                if (objectiveInput) objectiveInput.value = "";
                const initialInput = form.querySelector("#AhorroInicial");
                if (initialInput) initialInput.value = "";
                const dateInput = form.querySelector("#FechaObjetivo");
                if (dateInput) dateInput.value = "";
                const frequencyInput = form.querySelector("#Frecuencia");
                if (frequencyInput) frequencyInput.value = "Mensual";
                form.querySelectorAll(".field-validation-error, .metasFormularioResumen, .metas-form-general-error").forEach((element) => element.remove());
                form.querySelectorAll("[aria-invalid='true']").forEach((field) => field.setAttribute("aria-invalid", "false"));
                if (submitButton) {
                    submitButton.disabled = false;
                    submitButton.removeAttribute("aria-disabled");
                }
            };

            const closeDialog = () => {
                if (!dialog || !dialog.open) return;
                dialog.close();
                document.body.style.overflow = "";
                resetForm();
                trigger?.focus();
            };

            const openDialog = () => {
                if (!dialog) return;
                if (dialog.open) return;
                resetForm();
                dialog.showModal();
                document.body.style.overflow = "hidden";
                const firstInput = dialog.querySelector("#NombreMeta");
                if (firstInput) firstInput.focus();
            };

            if (trigger && dialog) {
                trigger.addEventListener("click", openDialog);
            }

            closeButtons.forEach((button) => {
                button.addEventListener("click", closeDialog);
            });

            dialog?.addEventListener("cancel", (event) => {
                event.preventDefault();
                closeDialog();
            });

            dialog?.addEventListener("click", (event) => {
                if (event.target === dialog) {
                    closeDialog();
                }
            });

            dialog?.addEventListener("keydown", (event) => {
                if (event.key !== "Tab" || !dialog.open) return;
                const focusable = Array.from(dialog.querySelectorAll(focusableSelector)).filter((element) => {
                    const style = window.getComputedStyle(element);
                    return style.display !== "none" && style.visibility !== "hidden";
                });
                if (focusable.length === 0) return;
                const first = focusable[0];
                const last = focusable[focusable.length - 1];
                if (event.shiftKey && document.activeElement === first) {
                    event.preventDefault();
                    last.focus();
                } else if (!event.shiftKey && document.activeElement === last) {
                    event.preventDefault();
                    first.focus();
                }
            });

            form?.addEventListener("submit", () => {
                if (submitButton) {
                    submitButton.disabled = true;
                    submitButton.setAttribute("aria-disabled", "true");
                }
            });

            if (dialog && dialog.dataset.openModal === "true") {
                dialog.showModal();
                document.body.style.overflow = "hidden";
                const firstInvalidField = dialog.querySelector('[aria-invalid="true"]');
                (firstInvalidField ?? dialog.querySelector("#NombreMeta"))?.focus();
            }
        })();
    
};
window.MoneyUpInit();
