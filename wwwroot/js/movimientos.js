window.MoneyUpInit = () => {
window.moneyUpListeners?.abort();
window.moneyUpListeners = new AbortController();
const signal = window.moneyUpListeners.signal;

const filtroAnio = document.querySelector("[data-period-year]");
const filtroMes = document.querySelector("[data-period-month]");
if (filtroAnio && filtroMes && !filtroAnio.disabled) {
    const todosLosMeses = [...filtroMes.options].map(opcion => opcion.cloneNode(true));
    const actualizarMeses = () => {
        const mesElegido = filtroMes.value;
        filtroMes.replaceChildren(...todosLosMeses.filter(opcion => opcion.dataset.year === filtroAnio.value).map(opcion => opcion.cloneNode(true)));
        if ([...filtroMes.options].some(opcion => opcion.value === mesElegido)) filtroMes.value = mesElegido;
    };
    actualizarMeses();
    filtroAnio.addEventListener("change", actualizarMeses, { signal });
}

        (() => {
            const trigger = document.querySelector("[data-open-movement-modal]");
            const dialog = document.getElementById("nuevo-movimiento-modal");
            if (!trigger || !dialog) {
                return;
            }

            const selectorStep = dialog.querySelector("[data-step='selector']");
            const ingresoStep = dialog.querySelector("[data-step='ingreso']");
            const gastoStep = dialog.querySelector("[data-step='gasto']");
            const ingresoFormElement = dialog.querySelector("#movimiento-ingreso-form");
            const gastoFormElement = dialog.querySelector("#movimiento-gasto-form");
            const form = ingresoFormElement;
            const closeButtons = dialog.querySelectorAll("[data-close-movement-modal]");
            const backButtons = dialog.querySelectorAll("[data-back-to-selector]");
            const choiceButtons = dialog.querySelectorAll("[data-choice]");
            const message = dialog.querySelector("#movimientoMensaje");
            const focusableSelector = [
                "button:not([disabled])",
                "[href]",
                "input:not([disabled])",
                "select:not([disabled])",
                "textarea:not([disabled])",
                "[tabindex]:not([tabindex='-1'])"
            ].join(", ");

            const getActiveStep = () => {
                if (gastoStep && !gastoStep.hidden) {
                    return gastoStep;
                }
                if (ingresoStep && !ingresoStep.hidden) {
                    return ingresoStep;
                }
                return selectorStep;
            };

            const getActiveForm = () => {
                const kind = dialog.dataset.openFormType || "ingreso";
                return kind === "gasto" ? gastoFormElement : ingresoFormElement;
            };

            const resetFormState = (targetForm) => {
                if (!targetForm) {
                    return;
                }

                targetForm.reset();
                targetForm.querySelectorAll("[data-request-message], [data-server-error]").forEach(e => e.remove());

                const amountInput = targetForm.querySelector("input[name='Monto']");
                if (amountInput) {
                    amountInput.value = "";
                }

                const categoryInput = targetForm.querySelector("select[name='IdCategoria']");
                if (categoryInput) {
                    categoryInput.value = "";
                }

                const dateInput = targetForm.querySelector("input[name='FechaMovimiento']");
                if (dateInput) {
                    const formatLocalDate = (date) => {
                        const year = date.getFullYear();
                        const month = String(date.getMonth() + 1).padStart(2, "0");
                        const day = String(date.getDate()).padStart(2, "0");
                        return `${year}-${month}-${day}`;
                    };

                    dateInput.value = formatLocalDate(new Date());
                }

                const radioUnique = targetForm.querySelector("input[name='Repeticion'][value='unico']");
                if (radioUnique) {
                    radioUnique.checked = true;
                }

                targetForm.querySelectorAll(".field-validation-error").forEach((error) => error.remove());

                targetForm.querySelectorAll("[aria-invalid]").forEach((field) => {
                    field.setAttribute("aria-invalid", "false");
                });

                targetForm.querySelectorAll(".input-validation-error, .field-validation-error, .validation-summary-errors").forEach((element) => {
                    element.classList.remove("input-validation-error", "field-validation-error", "validation-summary-errors");
                });

                const submitButton = targetForm.querySelector("button[type='submit']");
                if (submitButton) {
                    submitButton.disabled = false;
                    submitButton.removeAttribute("aria-disabled");
                }
            };

            const hideMessage = () => {
                if (!message) {
                    return;
                }
                message.textContent = "";
                message.hidden = true;
            };

            const scrollStepToTop = () => {
                const panel = dialog.querySelector(".panelModalMovimiento");
                if (panel) {
                    panel.scrollTop = 0;
                }
            };

            const showSelector = () => {
                if (selectorStep) selectorStep.hidden = false;
                if (ingresoStep) ingresoStep.hidden = true;
                if (gastoStep) gastoStep.hidden = true;
                dialog.setAttribute("aria-labelledby", "nuevo-movimiento-title");
                dialog.setAttribute("aria-describedby", "nuevo-movimiento-description");
                hideMessage();
                scrollStepToTop();

                if (dialog.dataset.openForm === "true" && dialog.dataset.hasServerErrors === "true") {
                    showForm(dialog.dataset.openFormType === "gasto" ? "gasto" : "ingreso");
                    return;
                }

                if (selectorStep) {
                    const firstSelectorButton = selectorStep.querySelector("button:not([disabled])");
                    if (firstSelectorButton) {
                        firstSelectorButton.focus();
                    }
                }
            };

            const showForm = (kind = "ingreso") => {
                if (selectorStep) selectorStep.hidden = true;
                if (ingresoStep) ingresoStep.hidden = kind !== "ingreso";
                if (gastoStep) gastoStep.hidden = kind !== "gasto";

                const selectedStep = kind === "gasto" ? gastoStep : ingresoStep;
                const selectedForm = kind === "gasto" ? gastoFormElement : ingresoFormElement;
                dialog.dataset.openFormType = kind;
                dialog.setAttribute("aria-labelledby", kind === "gasto" ? "movimiento-gasto-title" : "movimiento-ingreso-title");
                dialog.setAttribute("aria-describedby", kind === "gasto" ? "movimiento-gasto-description" : "movimiento-ingreso-description");
                scrollStepToTop();

                const firstField = selectedForm?.querySelector("input, select, button");
                if (firstField) {
                    firstField.focus();
                }

                if (selectedStep) {
                    const activeField = selectedStep.querySelector("input, select, button:not([data-close-movement-modal])");
                    if (activeField) {
                        activeField.focus();
                    }
                }
            };

            const closeDialog = () => {
                if (!dialog.open) {
                    return;
                }
                dialog.close();
                hideMessage();
                document.body.style.overflow = "";

                dialog.dataset.openForm = "false";
                dialog.dataset.openFormType = "selector";
                dialog.dataset.hasServerErrors = "false";

                if (ingresoFormElement) {
                    resetFormState(ingresoFormElement);
                }
                if (gastoFormElement) { 
                    resetFormState(gastoFormElement);
                }
                showSelector();
                trigger.focus();
            };

            const openDialog = () => {
                if (dialog.open) {
                    return;
                }

                const serverErrorState = dialog.dataset.openForm === "true" && dialog.dataset.hasServerErrors === "true";
                if (serverErrorState) {
                    dialog.showModal();
                    document.body.style.overflow = "hidden";
                    showForm(dialog.dataset.openFormType === "gasto" ? "gasto" : "ingreso");
                    return;
                }

                dialog.dataset.openForm = "false";
                dialog.dataset.openFormType = "selector";
                dialog.dataset.hasServerErrors = "false";
                if (ingresoFormElement) {
                    resetFormState(ingresoFormElement);
                }
                if (gastoFormElement) {
                    resetFormState(gastoFormElement);
                }
                dialog.showModal();
                document.body.style.overflow = "hidden";
                showSelector();
            };

            trigger.addEventListener("click", openDialog);

            closeButtons.forEach((button) => {
                button.addEventListener("click", closeDialog);
            });

            backButtons.forEach((button) => {
                button.addEventListener("click", () => {
                    if (ingresoFormElement) {
                        resetFormState(ingresoFormElement);
                    }
                    if (gastoFormElement) {
                        resetFormState(gastoFormElement);
                    }
                    showSelector();
                });
            });

            choiceButtons.forEach((button) => {
                button.addEventListener("click", () => {
                    const choice = button.dataset.choice || "ingreso";
                    if (choice === "ingreso") {
                        showForm("ingreso");
                        return;
                    }
                    if (choice === "gasto") {
                        showForm("gasto");
                        return;
                    }
                });
            });

            dialog.addEventListener("click", (event) => {
                if (event.target === dialog) {
                    closeDialog();
                }
            });

            dialog.addEventListener("cancel", (event) => {
                event.preventDefault();
                closeDialog();
            });

            dialog.addEventListener("close", () => {
                document.body.style.overflow = "";
            });

            dialog.addEventListener("keydown", (event) => {
                if (event.key !== "Tab") {
                    return;
                }

                const activeStep = getActiveStep();
                const currentStep = activeStep || selectorStep;
                const focusable = currentStep ? Array.from(currentStep.querySelectorAll(focusableSelector)).filter((element) => {
                    const style = window.getComputedStyle(element);
                    return style.visibility !== "hidden" && style.display !== "none";
                }) : [];

                if (focusable.length === 0) {
                    event.preventDefault();
                    return;
                }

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

            if (dialog.dataset.openForm === "true") {
                dialog.dataset.openFormType = dialog.dataset.openFormType || (dialog.dataset.openForm === "true" && dialog.dataset.hasServerErrors === "true" ? "gasto" : "ingreso");
                showForm(dialog.dataset.openFormType === "gasto" ? "gasto" : "ingreso");

                if (!dialog.open) {
                    dialog.showModal();
                }

                document.body.style.overflow = "hidden";

                const activeFormForFocus = getActiveForm();
                const firstInvalidField = activeFormForFocus?.querySelector('[aria-invalid="true"]');
                firstInvalidField?.focus();
            } else {
                showSelector();
            }
        })();
    

        (() => {
            const menuButtons = document.querySelectorAll("[data-movement-menu-button]");
            const deleteButtons = document.querySelectorAll("[data-delete-movement]");
            const deleteDialog = document.getElementById("eliminarMovimientoDialogo");
            const deleteForm = document.getElementById("eliminarMovimientoFormulario");
            const deleteName = deleteDialog?.querySelector("[data-delete-movement-name]");
            const deleteImpact = deleteDialog?.querySelector("[data-delete-movement-impact]");
            const closeDeleteButtons = document.querySelectorAll("[data-close-delete-dialog]");
            const deleteSubmitButton = document.querySelector("[data-delete-submit]");
            let lastTriggeredMenuButton = null;

            const formatCurrency = (value) => {
                const number = Number(value || 0);
                return new Intl.NumberFormat("es-AR", {
                    style: "currency",
                    currency: "ARS",
                    minimumFractionDigits: 2,
                    maximumFractionDigits: 2
                }).format(number);
            };

            const closeAllMenus = () => {
                document.querySelectorAll(".menuAccionesTabla").forEach((menu) => {
                    menu.hidden = true;
                    menu.previousElementSibling?.setAttribute("aria-expanded", "false");
                });
            };

            const closeDeleteDialog = () => {
                if (deleteDialog && deleteDialog.open) {
                    deleteDialog.close();
                }
                document.body.style.overflow = "";
                if (lastTriggeredMenuButton) {
                    lastTriggeredMenuButton.focus();
                }
            };

            const openDeleteDialog = (button) => {
                if (!deleteDialog || !deleteForm || !deleteName || !deleteImpact) {
                    return;
                }

                const movementOrigin = (button.dataset.movementOrigin || "Movimiento").toLowerCase();
                if (movementOrigin !== "movimiento") {
                    closeAllMenus();
                    return;
                }

                lastTriggeredMenuButton = button.closest(".grupoAccionesTabla")?.querySelector("[data-movement-menu-button]") || button;

                const movementId = button.dataset.movementId;
                const movementName = button.dataset.movementName || "movimiento";
                const movementType = button.dataset.movementType || "Gasto";
                const movementAmount = button.dataset.movementAmount || "0";

                deleteName.textContent = movementName;

                const amountText = formatCurrency(Number(String(movementAmount).replace(",", ".")) || 0);
                if (movementType === "Gasto") {
                    deleteImpact.textContent = `Al eliminar este gasto, tu saldo disponible aumentará en ${amountText}.`;
                } else {
                    deleteImpact.textContent = `Al eliminar este ingreso, tu saldo disponible disminuirá en ${amountText}.`;
                }

                const hiddenId = deleteForm.querySelector('input[name="idMovimiento"]');
                if (hiddenId) {
                    hiddenId.value = movementId;
                }

                const hiddenOrigin = deleteForm.querySelector('input[name="origen"]');
                if (hiddenOrigin) {
                    hiddenOrigin.value = "Movimiento";
                }

                deleteDialog.showModal();
                document.body.style.overflow = "hidden";

                if (deleteSubmitButton) {
                    deleteSubmitButton.disabled = false;
                    deleteSubmitButton.removeAttribute("aria-disabled");
                }

                closeAllMenus();
                const cancelButton = deleteDialog.querySelector('[data-close-delete-dialog]');
                cancelButton?.focus();
            };

            menuButtons.forEach((button) => {
                button.addEventListener("click", (event) => {
                    event.stopPropagation();
                    const menu = button.nextElementSibling;
                    const isOpen = menu && !menu.hidden;

                    closeAllMenus();

                    if (menu && !isOpen) {
                        menu.hidden = false;
                        button.setAttribute("aria-expanded", "true");
                    }
                });
            });

            deleteButtons.forEach((button) => {
                button.addEventListener("click", () => {
                    openDeleteDialog(button);
                });
            });

            document.querySelector("#moneyup-content").addEventListener("click", (event) => {
                const menuTarget = event.target.closest(".menuAccionesTabla");
                const actionTarget = event.target.closest("[data-movement-menu-button]");
                const deleteTarget = event.target.closest("[data-delete-movement]");

                if (!menuTarget && !actionTarget && !deleteTarget) {
                    closeAllMenus();
                }
            });

            closeDeleteButtons.forEach((button) => {
                button.addEventListener("click", () => {
                    closeDeleteDialog();
                });
            });

            if (deleteDialog) {
                deleteDialog.addEventListener("cancel", (event) => {
                    event.preventDefault();
                    closeDeleteDialog();
                });

                deleteDialog.addEventListener("close", () => {
                    document.body.style.overflow = "";
                });
            }

            document.querySelector("#moneyup-content").addEventListener("keydown", (event) => {
                if (event.key === "Escape" && deleteDialog && deleteDialog.open) {
                    event.preventDefault();
                    closeDeleteDialog();
                }
            });
        })();
    
};
window.MoneyUpInit();
