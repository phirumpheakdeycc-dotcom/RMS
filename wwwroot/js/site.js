document.addEventListener("DOMContentLoaded", function () {
    // Mobile sidebar toggle
    const sidebar = document.getElementById("posSidebar");
    const toggleBtn = document.getElementById("sidebarToggleBtn");
    const closeBtn = document.getElementById("sidebarCloseBtn");

    if (toggleBtn && sidebar) {
        toggleBtn.addEventListener("click", () => sidebar.classList.add("open"));
    }
    if (closeBtn && sidebar) {
        closeBtn.addEventListener("click", () => sidebar.classList.remove("open"));
    }

    // Menu Item image preview
    const imageInput = document.getElementById("ImageFile");
    const imagePreview = document.getElementById("imagePreview");
    if (imageInput && imagePreview) {
        imageInput.addEventListener("change", function (e) {
            const file = e.target.files && e.target.files[0];
            if (file) {
                const reader = new FileReader();
                reader.onload = ev => { imagePreview.src = ev.target.result; };
                reader.readAsDataURL(file);
            }
        });
    }

    // =========================================================================
    // 1. Split-Screen POS Terminal (Orders/Create)
    // =========================================================================
    const posTerminal = document.getElementById("posTerminal");
    if (posTerminal) {
        const dishTiles = Array.from(document.querySelectorAll(".pos-dish-tile:not(.pos-combo-tile)"));
        const comboTiles = Array.from(document.querySelectorAll(".pos-combo-tile"));
        const catTabs = document.querySelectorAll(".pos-cat-tab");
        const menuSearch = document.getElementById("posMenuSearch");
        const ticketList = document.getElementById("posTicketItems");
        const emptyMsg = document.getElementById("posEmptyTicket");
        const subtotalEl = document.getElementById("posSubtotal");
        const discountInput = document.getElementById("DiscountPercent");
        const discountAmtEl = document.getElementById("posDiscountAmount");
        const taxEl = document.getElementById("posTax");
        const grandTotalEl = document.getElementById("posGrandTotal");
        const orderTypeSelect = document.getElementById("OrderType");
        const tableSelectGroup = document.getElementById("posTableGroup");
        const deliveryGroup = document.getElementById("posDeliveryGroup");

        let activeCategory = "all";
        const lockedCart = []; // { id, name, price, qty } - cannot be edited or removed
        const cart = []; // { id, name, price, qty } - editable / newly added
        const isCreatePos = !posTerminal.hasAttribute("data-initial-cart");
        const DRAFT_KEY = "bistropos_create_draft";
        const diningTableSelect = document.getElementById("DiningTableId");
        const tableOrRiderInput = document.getElementById("TableOrRider");

        function saveDraft() {
            if (!isCreatePos) return;
            try {
                const draft = {
                    cart: cart,
                    orderType: orderTypeSelect ? orderTypeSelect.value : "0",
                    diningTableId: diningTableSelect ? diningTableSelect.value : "",
                    tableOrRider: tableOrRiderInput ? tableOrRiderInput.value : "",
                    discountPercent: discountInput ? discountInput.value : "0"
                };
                sessionStorage.setItem(DRAFT_KEY, JSON.stringify(draft));
            } catch (e) {
                console.error("Failed to save POS draft", e);
            }
        }

        if (isCreatePos) {
            const navEntry = performance.getEntriesByType("navigation")[0];
            if (navEntry && navEntry.type === "reload") {
                sessionStorage.removeItem(DRAFT_KEY);
            } else {
                const savedRaw = sessionStorage.getItem(DRAFT_KEY);
                if (savedRaw) {
                    try {
                        const saved = JSON.parse(savedRaw);
                        if (Array.isArray(saved.cart)) {
                            saved.cart.forEach(item => {
                                cart.push({
                                    id: Number(item.id),
                                    name: String(item.name),
                                    price: Number(item.price),
                                    qty: Number(item.qty)
                                });
                            });
                        }
                        if (orderTypeSelect && saved.orderType !== undefined) {
                            orderTypeSelect.value = String(saved.orderType);
                        }
                        const urlParams = new URLSearchParams(window.location.search);
                        if (diningTableSelect && !urlParams.has("diningTableId") && saved.diningTableId !== undefined) {
                            diningTableSelect.value = String(saved.diningTableId);
                        }
                        if (tableOrRiderInput && saved.tableOrRider !== undefined) {
                            tableOrRiderInput.value = String(saved.tableOrRider);
                        }
                        if (discountInput && saved.discountPercent !== undefined) {
                            discountInput.value = String(saved.discountPercent);
                        }
                    } catch (e) {
                        console.error("Failed to restore POS draft", e);
                    }
                }
            }
        }

        const initialCartAttr = posTerminal.getAttribute("data-initial-cart");
        const taxRatePct = parseFloat(posTerminal.getAttribute("data-tax-rate") || "10") || 0;
        const serviceRatePct = parseFloat(posTerminal.getAttribute("data-service-rate") || "0") || 0;
        const currencySymbol = posTerminal.getAttribute("data-currency") || "$";
        const exchangeRate = parseFloat(posTerminal.getAttribute("data-exchange-rate") || "1") || 1;
        const roundingMode = posTerminal.getAttribute("data-rounding") || "none";

        function formatMoney(usdAmount) {
            const converted = usdAmount * exchangeRate;
            if (currencySymbol === "៛") {
                return Math.round(converted).toLocaleString() + "៛";
            }
            return currencySymbol + converted.toFixed(2);
        }
        let activePromos = [];
        try {
            const rawPromos = posTerminal.getAttribute("data-promotions");
            if (rawPromos) activePromos = JSON.parse(rawPromos) || [];
        } catch (e) {
            activePromos = [];
        }

        if (initialCartAttr) {
            try {
                const parsed = JSON.parse(initialCartAttr);
                if (Array.isArray(parsed)) {
                    parsed.forEach(item => {
                        const entry = {
                            id: Number(item.id),
                            categoryId: Number(item.categoryId || 0),
                            name: String(item.name),
                            price: Number(item.price),
                            qty: Number(item.qty)
                        };
                        if (item.locked) {
                            lockedCart.push(entry);
                        } else {
                            cart.push(entry);
                        }
                    });
                }
            } catch (e) {
                console.error("Failed to parse initial cart", e);
            }
        }

        function toggleOrderTypeFields() {
            if (!orderTypeSelect) return;
            const val = orderTypeSelect.value; // 0 = DineIn, 1 = Takeaway, 2 = Delivery
            if (tableSelectGroup) {
                if (val === "0") {
                    tableSelectGroup.classList.remove("d-none");
                } else {
                    tableSelectGroup.classList.add("d-none");
                    if (diningTableSelect) diningTableSelect.value = "";
                }
            }
            if (deliveryGroup) {
                deliveryGroup.classList.toggle("d-none", val !== "2");
            }
        }

        if (orderTypeSelect) {
            orderTypeSelect.addEventListener("change", toggleOrderTypeFields);
            toggleOrderTypeFields();
        }

        function filterMenuGrid() {
            const term = (menuSearch ? menuSearch.value : "").trim().toLowerCase();
            dishTiles.forEach(tile => {
                const cat = tile.getAttribute("data-category");
                const hasDisc = tile.getAttribute("data-has-discount") === "true";
                const name = (tile.getAttribute("data-name") || "").toLowerCase();
                const matchesCat = activeCategory === "all" ||
                    (activeCategory === "discount" ? hasDisc : cat === activeCategory);
                const matchesTerm = !term || name.includes(term);
                tile.classList.toggle("d-none", !(matchesCat && matchesTerm));
            });
            comboTiles.forEach(tile => {
                const name = (tile.getAttribute("data-name") || "").toLowerCase();
                const matchesTerm = !term || name.includes(term);
                tile.classList.toggle("d-none", !(activeCategory === "discount" && matchesTerm));
            });
        }

        comboTiles.forEach(btn => {
            btn.addEventListener("click", function () {
                const ids = (this.getAttribute("data-item-ids") || "")
                    .split(",")
                    .map(s => parseInt(s.trim(), 10))
                    .filter(n => n > 0);
                ids.forEach(id => {
                    const tile = document.querySelector(`.pos-dish-tile:not(.pos-combo-tile)[data-id="${id}"]`);
                    if (!tile) return;
                    const categoryId = parseInt(tile.getAttribute("data-category") || "0", 10);
                    const name = tile.getAttribute("data-name");
                    const price = parseFloat(tile.getAttribute("data-price") || "0");
                    const existing = cart.find(c => c.id === id);
                    if (existing) {
                        if (existing.qty < 100) existing.qty++;
                    } else {
                        cart.push({ id, categoryId, name, price, qty: 1 });
                    }
                });
                renderCart();
            });
        });

        catTabs.forEach(tab => {
            tab.addEventListener("click", function (e) {
                e.preventDefault();
                catTabs.forEach(t => t.classList.remove("active"));
                this.classList.add("active");
                activeCategory = this.getAttribute("data-category") || "all";
                filterMenuGrid();
            });
        });

        if (menuSearch) {
            menuSearch.addEventListener("input", filterMenuGrid);
        }

        function updateTotals() {
            const allItems = [...lockedCart, ...cart];
            const subtotal = allItems.reduce((sum, item) => sum + (item.price * item.qty), 0);

            let promoDiscount = 0;
            activePromos.forEach(p => {
                const catIds = Array.isArray(p.targetCategoryIds) ? p.targetCategoryIds.map(Number) : [];
                const itemIds = Array.isArray(p.targetMenuItemIds) ? p.targetMenuItemIds.map(Number) : [];

                // Multi-item MenuItem promotion = Combo: requires all items in the combo
                if (p.targetType === "MenuItem" && itemIds.length > 1) {
                    const qtyByItem = {};
                    const priceByItem = {};
                    allItems.forEach(item => {
                        qtyByItem[item.id] = (qtyByItem[item.id] || 0) + item.qty;
                        priceByItem[item.id] = item.price;
                    });
                    const comboCount = Math.min(...itemIds.map(id => qtyByItem[id] || 0));
                    if (comboCount <= 0) return;

                    const singleComboPrice = itemIds.reduce((s, id) => s + (priceByItem[id] || 0), 0);
                    const comboSub = comboCount * singleComboPrice;

                    if (p.ruleType === "PercentDiscount") {
                        promoDiscount += comboSub * (Math.min(100, Math.max(0, Number(p.discountValue || 0))) / 100);
                    } else if (p.ruleType === "FixedDiscount") {
                        promoDiscount += Math.min(comboSub, comboCount * Math.max(0, Number(p.discountValue || 0)));
                    } else if (p.ruleType === "BuyXGetYFree") {
                        const buyQ = Math.max(1, Number(p.buyQuantity || 1));
                        const freeQ = Math.max(1, Number(p.freeQuantity || 1));
                        const freeSets = Math.floor(comboCount / (buyQ + freeQ)) * freeQ;
                        promoDiscount += freeSets * singleComboPrice;
                    }
                    return;
                }

                const matching = allItems.filter(item => {
                    if (p.targetType === "Category") return catIds.includes(item.categoryId);
                    if (p.targetType === "MenuItem") return itemIds.includes(item.id);
                    return true;
                });
                if (!matching.length) return;

                const targetSub = matching.reduce((s, item) => s + (item.price * item.qty), 0);
                if (p.ruleType === "PercentDiscount") {
                    promoDiscount += targetSub * (Math.min(100, Math.max(0, Number(p.discountValue || 0))) / 100);
                } else if (p.ruleType === "FixedDiscount") {
                    promoDiscount += Math.min(targetSub, Math.max(0, Number(p.discountValue || 0)));
                } else if (p.ruleType === "BuyXGetYFree") {
                    const buyQ = Math.max(1, Number(p.buyQuantity || 1));
                    const freeQ = Math.max(1, Number(p.freeQuantity || 1));
                    const bundle = buyQ + freeQ;
                    const totalQty = matching.reduce((s, item) => s + item.qty, 0);
                    let freeUnits = Math.floor(totalQty / bundle) * freeQ;
                    const sorted = [...matching].sort((a, b) => a.price - b.price);
                    sorted.forEach(item => {
                        if (freeUnits <= 0) return;
                        const take = Math.min(item.qty, freeUnits);
                        promoDiscount += take * item.price;
                        freeUnits -= take;
                    });
                }
            });

            const discPct = Math.min(100, Math.max(0, parseFloat(discountInput ? discountInput.value : "0") || 0));
            const manualDiscAmt = subtotal * (discPct / 100);
            const totalDisc = Math.min(subtotal, promoDiscount + manualDiscAmt);
            const discountedSub = Math.max(0, subtotal - totalDisc);
            const tax = discountedSub * (taxRatePct / 100);
            const svc = discountedSub * (serviceRatePct / 100);
            const taxAndSvc = tax + svc;
            const rawGrand = discountedSub + taxAndSvc;

            let grand = rawGrand;
            if (roundingMode === "nearest_005") {
                grand = Math.round(rawGrand * 20) / 20;
            } else if (roundingMode === "nearest_1") {
                grand = Math.round(rawGrand);
            }

            const promoAmtEl = document.getElementById("posPromoAmount");
            if (promoAmtEl) {
                promoAmtEl.textContent = "-" + formatMoney(totalDisc);
                promoAmtEl.classList.toggle("text-success", totalDisc > 0.001);
                promoAmtEl.classList.toggle("text-muted", totalDisc <= 0.001);
            }

            if (subtotalEl) subtotalEl.textContent = formatMoney(subtotal);
            if (discountAmtEl) discountAmtEl.textContent = "-" + formatMoney(manualDiscAmt);
            if (taxEl) taxEl.textContent = formatMoney(taxAndSvc);
            if (grandTotalEl) grandTotalEl.textContent = formatMoney(grand);
            if (grandTotalEl) grandTotalEl.setAttribute("data-usd-total", grand.toFixed(2));
        }

        function renderCart() {
            ticketList.innerHTML = "";
            const hasAny = lockedCart.length > 0 || cart.length > 0;
            if (emptyMsg) {
                emptyMsg.classList.toggle("d-none", hasAny);
            }

            let formIndex = 0;

            // Render locked items first (read-only)
            lockedCart.forEach((item) => {
                const row = document.createElement("div");
                row.className = "d-flex align-items-center justify-content-between py-2 border-bottom";
                row.innerHTML = `
                    <div class="pe-2" style="min-width: 0; flex: 1;">
                        <div class="fw-medium text-truncate">${item.name}</div>
                        <div class="small text-muted num">$${item.price.toFixed(2)} &times; ${item.qty}</div>
                        <input type="hidden" name="Items[${formIndex}].MenuItemId" value="${item.id}" />
                        <input type="hidden" name="Items[${formIndex}].Quantity" value="${item.qty}" />
                    </div>
                    <div class="fw-semibold num text-end text-muted" style="width: 72px;">${formatMoney(item.price * item.qty)}</div>
                `;
                formIndex++;
                ticketList.appendChild(row);
            });

            // Render editable / newly added items
            cart.forEach((item, index) => {
                const row = document.createElement("div");
                row.className = "d-flex align-items-center justify-content-between py-2 border-bottom";
                row.innerHTML = `
                    <div class="pe-2" style="min-width: 0; flex: 1;">
                        <div class="fw-medium text-truncate">${item.name}</div>
                        <div class="small text-muted num">${formatMoney(item.price)} each</div>
                        <input type="hidden" name="Items[${formIndex}].MenuItemId" value="${item.id}" />
                        <input type="hidden" name="Items[${formIndex}].Quantity" value="${item.qty}" />
                    </div>
                    <div class="d-flex align-items-center gap-2">
                        <div class="btn-group btn-group-sm" role="group">
                            <button type="button" class="btn btn-outline-hairline px-2 pos-qty-dec">-</button>
                            <span class="btn btn-outline-hairline px-2 num disabled" style="opacity:1;">${item.qty}</span>
                            <button type="button" class="btn btn-outline-hairline px-2 pos-qty-inc">+</button>
                        </div>
                        <div class="fw-semibold num text-end" style="width: 72px;">${formatMoney(item.price * item.qty)}</div>
                        <button type="button" class="btn btn-sm btn-link text-muted p-0 ms-1 pos-qty-rem" title="Remove">&times;</button>
                    </div>
                `;
                formIndex++;

                row.querySelector(".pos-qty-dec").addEventListener("click", () => {
                    if (item.qty > 1) {
                        item.qty--;
                    } else {
                        cart.splice(index, 1);
                    }
                    renderCart();
                });

                row.querySelector(".pos-qty-inc").addEventListener("click", () => {
                    if (item.qty < 100) item.qty++;
                    renderCart();
                });

                row.querySelector(".pos-qty-rem").addEventListener("click", () => {
                    cart.splice(index, 1);
                    renderCart();
                });

                ticketList.appendChild(row);
            });

            updateTotals();
            saveDraft();
        }

        dishTiles.forEach(tile => {
            tile.addEventListener("click", function () {
                const id = parseInt(this.getAttribute("data-id"), 10);
                const categoryId = parseInt(this.getAttribute("data-category") || "0", 10);
                const name = this.getAttribute("data-name");
                const price = parseFloat(this.getAttribute("data-price") || "0");

                const existing = cart.find(c => c.id === id);
                if (existing) {
                    if (existing.qty < 100) existing.qty++;
                } else {
                    cart.push({ id, categoryId, name, price, qty: 1 });
                }
                renderCart();
            });
        });

        if (discountInput) {
            discountInput.addEventListener("input", () => {
                updateTotals();
                saveDraft();
            });
        }

        if (orderTypeSelect) {
            orderTypeSelect.addEventListener("change", saveDraft);
        }
        if (diningTableSelect) {
            diningTableSelect.addEventListener("change", saveDraft);
        }
        if (tableOrRiderInput) {
            tableOrRiderInput.addEventListener("change", saveDraft);
        }

        posTerminal.addEventListener("submit", () => {
            if (isCreatePos) {
                sessionStorage.removeItem(DRAFT_KEY);
            }
        });

        // Payment Modal on Orders/Create
        const posPayBtn = document.getElementById("posPayBtn");
        const payModalEl = document.getElementById("posPaymentModal");
        if (posPayBtn && payModalEl) {
            const payModal = new bootstrap.Modal(payModalEl);
            const payMethodInput = document.getElementById("posPaymentMethodInput");
            const payModalTotal = document.getElementById("payModalTotal");
            const payCashSection = document.getElementById("payCashSection");
            const payDigitalSection = document.getElementById("payDigitalSection");
            const payDigitalLabel = document.getElementById("payDigitalLabel");
            const payCashReceived = document.getElementById("payCashReceived");
            const payCashChange = document.getElementById("payCashChange");
            const payConfirmBtn = document.getElementById("payConfirmSubmitBtn");

            function getGrandTotalUsd() {
                return parseFloat(grandTotalEl ? (grandTotalEl.getAttribute("data-usd-total") || "0") : "0") || 0;
            }

            function getGrandTotalDisplayValue() {
                return getGrandTotalUsd() * exchangeRate;
            }

            function updateCashChange() {
                const dueDisp = getGrandTotalDisplayValue();
                const rec = parseFloat(payCashReceived ? payCashReceived.value : "0") || 0;
                const changeDisp = Math.max(0, rec - dueDisp);
                if (payCashChange) {
                    payCashChange.textContent = currencySymbol === "៛"
                        ? Math.round(changeDisp).toLocaleString() + "៛"
                        : currencySymbol + changeDisp.toFixed(2);
                }
            }

            posPayBtn.addEventListener("click", () => {
                if (cart.length === 0) {
                    alert("Please add at least one dish to the order.");
                    return;
                }
                const dueUsd = getGrandTotalUsd();
                const dueDisp = getGrandTotalDisplayValue();
                if (payModalTotal) payModalTotal.textContent = formatMoney(dueUsd);
                if (payCashReceived) {
                    payCashReceived.value = currencySymbol === "៛"
                        ? Math.round(dueDisp).toString()
                        : dueDisp.toFixed(2);
                }
                updateCashChange();
                payModal.show();
            });

            payModalEl.querySelectorAll(".pay-method-btn").forEach(btn => {
                btn.addEventListener("click", function () {
                    payModalEl.querySelectorAll(".pay-method-btn").forEach(b => b.classList.remove("active"));
                    this.classList.add("active");
                    const method = this.getAttribute("data-method") || "Cash";
                    if (payMethodInput) payMethodInput.value = method;

                    if (method === "Cash") {
                        payCashSection.classList.remove("d-none");
                        payDigitalSection.classList.add("d-none");
                    } else {
                        payCashSection.classList.add("d-none");
                        payDigitalSection.classList.remove("d-none");
                        if (payDigitalLabel) {
                            payDigitalLabel.textContent = method === "KHQR"
                                ? "Scan KHQR to Pay"
                                : method === "QR"
                                    ? "Scan QR Code to Pay"
                                    : "Bank / Card Transfer";
                        }
                    }
                });
            });

            if (payCashReceived) {
                payCashReceived.addEventListener("input", updateCashChange);
            }

            payModalEl.querySelectorAll(".pay-quick-cash").forEach(btn => {
                btn.addEventListener("click", function () {
                    const isExact = this.getAttribute("data-exact") === "true";
                    const val = isExact ? getGrandTotalDisplayValue() : parseFloat(this.getAttribute("data-amt") || "0");
                    if (payCashReceived) {
                        payCashReceived.value = currencySymbol === "៛" ? Math.round(val).toString() : val.toFixed(2);
                    }
                    updateCashChange();
                });
            });

            if (payConfirmBtn) {
                payConfirmBtn.addEventListener("click", () => {
                    const cashInputHidden = document.getElementById("posCashReceivedInput");
                    if (cashInputHidden) {
                        if (payMethodInput && payMethodInput.value === "Cash" && payCashReceived) {
                            const recDisp = parseFloat(payCashReceived.value || "0") || 0;
                            const recUsd = exchangeRate > 0 ? (recDisp / exchangeRate) : recDisp;
                            cashInputHidden.value = recUsd.toFixed(2);
                        } else {
                            cashInputHidden.value = "0";
                        }
                    }
                    if (isCreatePos) {
                        sessionStorage.removeItem(DRAFT_KEY);
                    }
                    posTerminal.submit();
                });
            }
        }

        renderCart();
    }

    // =========================================================================
    // 2. Edit Order Form (Orders/Edit)
    // =========================================================================
    const itemsContainer = document.getElementById("orderItemsContainer");
    const addItemBtn = document.getElementById("addOrderItemBtn");
    const rowTemplate = document.getElementById("orderItemRowTemplate");
    const grandTotalEl = document.getElementById("orderGrandTotal");
    const editDiscountInput = document.getElementById("editDiscountPercent");

    if (itemsContainer && addItemBtn && rowTemplate) {
        function reindexRows() {
            const rows = itemsContainer.querySelectorAll(".order-item-row");
            rows.forEach((row, index) => {
                const select = row.querySelector(".menu-item-select");
                const qtyInput = row.querySelector(".qty-input");
                const removeBtn = row.querySelector(".remove-item-btn");
                if (select) select.name = `Items[${index}].MenuItemId`;
                if (qtyInput) qtyInput.name = `Items[${index}].Quantity`;
                if (removeBtn) removeBtn.disabled = rows.length <= 1;
            });
        }

        function recalculateEditTotals() {
            let subtotal = 0;
            itemsContainer.querySelectorAll(".order-item-row").forEach(row => {
                const select = row.querySelector(".menu-item-select");
                const qtyInput = row.querySelector(".qty-input");
                const subtotalEl = row.querySelector(".line-subtotal");

                const opt = select ? select.options[select.selectedIndex] : null;
                const price = opt ? parseFloat(opt.getAttribute("data-price") || "0") : 0;
                const qty = qtyInput ? Math.max(0, parseInt(qtyInput.value || "0", 10)) : 0;
                const lineTotal = price * qty;
                subtotal += lineTotal;
                if (subtotalEl) subtotalEl.textContent = "$" + lineTotal.toFixed(2);
            });

            const discPct = Math.min(100, Math.max(0, parseFloat(editDiscountInput ? editDiscountInput.value : "0") || 0));
            const discAmt = subtotal * (discPct / 100);
            const tax = Math.max(0, subtotal - discAmt) * 0.10;
            const grand = Math.max(0, subtotal - discAmt) + tax;

            if (grandTotalEl) grandTotalEl.textContent = "$" + grand.toFixed(2);
        }

        function attachRowEvents(row) {
            const select = row.querySelector(".menu-item-select");
            const qtyInput = row.querySelector(".qty-input");
            const removeBtn = row.querySelector(".remove-item-btn");
            if (select) select.addEventListener("change", recalculateEditTotals);
            if (qtyInput) {
                qtyInput.addEventListener("input", recalculateEditTotals);
                qtyInput.addEventListener("change", recalculateEditTotals);
            }
            if (removeBtn) {
                removeBtn.addEventListener("click", () => {
                    if (itemsContainer.querySelectorAll(".order-item-row").length > 1) {
                        row.remove();
                        reindexRows();
                        recalculateEditTotals();
                    }
                });
            }
        }

        itemsContainer.querySelectorAll(".order-item-row").forEach(attachRowEvents);
        reindexRows();
        recalculateEditTotals();

        if (editDiscountInput) {
            editDiscountInput.addEventListener("input", recalculateEditTotals);
        }

        addItemBtn.addEventListener("click", () => {
            const clone = rowTemplate.content.cloneNode(true);
            const newRow = clone.querySelector(".order-item-row");
            itemsContainer.appendChild(newRow);
            attachRowEvents(newRow);
            reindexRows();
            recalculateEditTotals();
        });
    }

    // =========================================================================
    // 3. Drag-and-Drop Reorder (Categories/Index & MenuItems/Index)
    // =========================================================================
    function initDragReorder(gridId, cardSelector, updateBadges) {
        const grid = document.getElementById(gridId);
        if (!grid || grid.getAttribute("data-reorderable") !== "true") return;

        const reorderUrl = grid.getAttribute("data-reorder-url");
        const tokenInput = grid.querySelector('input[name="__RequestVerificationToken"]');
        let draggedCard = null;

        grid.querySelectorAll(cardSelector).forEach(card => {
            card.addEventListener("dragstart", () => {
                draggedCard = card;
                card.classList.add("dragging");
            });

            card.addEventListener("dragend", async () => {
                card.classList.remove("dragging");
                draggedCard = null;

                const orderedIds = Array.from(grid.querySelectorAll(cardSelector))
                    .map(c => parseInt(c.getAttribute("data-id"), 10));

                if (reorderUrl && orderedIds.length > 0) {
                    try {
                        await fetch(reorderUrl, {
                            method: "POST",
                            headers: {
                                "Content-Type": "application/json",
                                "RequestVerificationToken": tokenInput ? tokenInput.value : ""
                            },
                            body: JSON.stringify(orderedIds)
                        });
                        if (updateBadges) {
                            grid.querySelectorAll(cardSelector).forEach((c, idx) => {
                                const badge = c.querySelector(".num:last-child");
                                if (badge && badge.textContent.startsWith("#")) {
                                    badge.textContent = "#" + (idx + 1);
                                }
                            });
                        }
                    } catch (err) {
                        console.error("Failed to save order", err);
                    }
                }
            });

            card.addEventListener("dragover", (e) => {
                e.preventDefault();
                if (!draggedCard || draggedCard === card) return;
                const rect = card.getBoundingClientRect();
                const after = (e.clientY - rect.top) > rect.height / 2 || (e.clientX - rect.left) > rect.width / 2;
                if (after) {
                    card.after(draggedCard);
                } else {
                    card.before(draggedCard);
                }
            });
        });
    }

    initDragReorder("categoryGrid", ".category-card", true);
    initDragReorder("menuGrid", ".menu-card", false);

    // Auto-dismiss top-right toast notifications after 2.5 seconds
    document.querySelectorAll("#appToastStack .toast-box").forEach(toast => {
        setTimeout(() => {
            toast.classList.add("toast-hiding");
            setTimeout(() => toast.remove(), 260);
        }, 2500);
    });

    // Seasonal Theme Edge Decorations (stays on corners & top edge, never enters workspace)
    const season = document.documentElement.getAttribute("data-season");
    const fxLayer = document.getElementById("seasonFxLayer");
    if (fxLayer && season && season !== "none") {
        const themes = {
            christmas: { tr: "❄️", br: "🎄", bl: "🎁", top: ["❄️", "✨", "❄️", "✨"] },
            khmer_new_year: { tr: "🪷", br: "🌼", bl: "✨", top: ["🌼", "✨", "🪷", "✨"] },
            lunar_new_year: { tr: "🏮", br: "🧧", bl: "🏮", top: ["🏮", "✨", "🏮", "✨"] },
            halloween: { tr: "🦇", br: "🎃", bl: "🍂", top: ["🦇", "✨", "🍂", "✨"] },
            valentine: { tr: "💕", br: "💝", bl: "💖", top: ["💖", "✨", "💕", "✨"] }
        };
        const cfg = themes[season];
        if (cfg) {
            const addEdgeEl = (cls, text, extraStyle) => {
                const el = document.createElement("span");
                el.className = `season-edge-item ${cls}`;
                el.textContent = text;
                if (extraStyle) Object.assign(el.style, extraStyle);
                fxLayer.appendChild(el);
            };
            addEdgeEl("season-corner-tr", cfg.tr);
            addEdgeEl("season-corner-br", cfg.br);
            addEdgeEl("season-edge-bl", cfg.bl);

            const topPositions = ["28%", "45%", "62%", "78%"];
            cfg.top.forEach((glyph, idx) => {
                addEdgeEl("season-edge-top", glyph, {
                    left: topPositions[idx],
                    animationDelay: `${(-idx * 0.8).toFixed(1)}s`
                });
            });
        }
    }

    // Global Confirmation Modal for form[data-confirm]
    const confirmModalEl = document.getElementById("appConfirmModal");
    const confirmMsgEl = document.getElementById("appConfirmMessage");
    const confirmOkBtn = document.getElementById("appConfirmOkBtn");
    let pendingConfirmForm = null;

    if (confirmModalEl && confirmMsgEl && confirmOkBtn) {
        const confirmModal = new bootstrap.Modal(confirmModalEl);
        document.addEventListener("submit", function (e) {
            const form = e.target;
            if (!form || !form.matches || !form.matches("form[data-confirm]")) return;
            if (form.dataset.confirmed === "true") {
                form.dataset.confirmed = "";
                return;
            }
            e.preventDefault();
            pendingConfirmForm = form;
            confirmMsgEl.textContent = form.getAttribute("data-confirm") || "Are you sure?";
            const isDanger = form.getAttribute("data-confirm-danger") === "true";
            confirmOkBtn.className = isDanger ? "btn btn-danger" : "btn btn-mono";
            confirmModal.show();
        });

        confirmOkBtn.addEventListener("click", function () {
            if (pendingConfirmForm) {
                const targetForm = pendingConfirmForm;
                pendingConfirmForm = null;
                targetForm.dataset.confirmed = "true";
                confirmModal.hide();
                targetForm.submit();
            }
        });
    }
});
