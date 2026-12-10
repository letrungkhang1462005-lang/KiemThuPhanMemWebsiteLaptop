/**
 * Lõi giao tiếp API bằng JavaScript Fetch cho LaptopStore.Web.
 * Tự động đính kèm JWT Bearer Token, xử lý khung JSON { success, message, data } và chống XSS khi render.
 */
const ApiClient = (() => {
    const TOKEN_KEY = "ls_jwt_token";
    const USER_KEY = "ls_current_user";

    function getBaseUrl() {
        return (window.API_BASE_URL || "http://localhost:5080").replace(/\/+$/, "");
    }

    function getToken() {
        return localStorage.getItem(TOKEN_KEY);
    }

    function getUser() {
        try {
            const raw = localStorage.getItem(USER_KEY);
            return raw ? JSON.parse(raw) : null;
        } catch {
            return null;
        }
    }

    function setSession(token, user) {
        localStorage.setItem(TOKEN_KEY, token);
        localStorage.setItem(USER_KEY, JSON.stringify(user));
        refreshNavbar();
    }

    function updateStoredUser(user) {
        localStorage.setItem(USER_KEY, JSON.stringify(user));
        refreshNavbar();
    }

    function clearSession() {
        localStorage.removeItem(TOKEN_KEY);
        localStorage.removeItem(USER_KEY);
        refreshNavbar();
    }

    function isLoggedIn() {
        return !!getToken() && !!getUser();
    }

    function isAdmin() {
        const u = getUser();
        return !!u && u.role === "ADMIN";
    }

    /**
     * Escape HTML bắt buộc cho mọi dữ liệu động trước khi đưa vào innerHTML để chống XSS.
     */
    function escapeHtml(value) {
        if (value === null || value === undefined) return "";
        return String(value)
            .replace(/&/g, "&amp;")
            .replace(/</g, "&lt;")
            .replace(/>/g, "&gt;")
            .replace(/"/g, "&quot;")
            .replace(/'/g, "&#39;");
    }

    function formatVnd(amount) {
        const num = Number(amount || 0);
        return num.toLocaleString("vi-VN") + " ₫";
    }

    function formatDate(isoStr) {
        if (!isoStr) return "";
        const d = new Date(isoStr);
        return d.toLocaleString("vi-VN", {
            day: "2-digit",
            month: "2-digit",
            year: "numeric",
            hour: "2-digit",
            minute: "2-digit"
        });
    }

    function getStatusBadgeHtml(status, statusText) {
        const label = escapeHtml(statusText || status);
        switch (status) {
            case "Pending":
                return `<span class="badge bg-warning text-dark"><i class="bi bi-hourglass-split me-1"></i>${label}</span>`;
            case "Shipping":
                return `<span class="badge bg-info text-dark"><i class="bi bi-truck me-1"></i>${label}</span>`;
            case "Completed":
                return `<span class="badge bg-success"><i class="bi bi-check-circle me-1"></i>${label}</span>`;
            case "Cancelled":
                return `<span class="badge bg-danger"><i class="bi bi-x-circle me-1"></i>${label}</span>`;
            default:
                return `<span class="badge bg-secondary">${label}</span>`;
        }
    }

    function showToast(message, type = "success") {
        const container = document.getElementById("toastContainer");
        if (!container) return;

        const bgClass = type === "error" ? "text-bg-danger"
            : type === "warning" ? "text-bg-warning"
            : type === "info" ? "text-bg-info"
            : "text-bg-success";

        const icon = type === "error" ? "bi-exclamation-octagon-fill"
            : type === "warning" ? "bi-exclamation-triangle-fill"
            : "bi-check-circle-fill";

        const toastEl = document.createElement("div");
        toastEl.className = `toast align-items-center ${bgClass} border-0 shadow`;
        toastEl.setAttribute("role", "alert");
        toastEl.innerHTML = `
            <div class="d-flex">
                <div class="toast-body fw-medium">
                    <i class="bi ${icon} me-2"></i>${escapeHtml(message)}
                </div>
                <button type="button" class="btn-close btn-close-white me-2 m-auto" data-bs-dismiss="toast"></button>
            </div>
        `;
        container.appendChild(toastEl);
        const toast = new bootstrap.Toast(toastEl, { delay: 3800 });
        toast.show();
        toastEl.addEventListener("hidden.bs.toast", () => toastEl.remove());
    }

    /**
     * Gọi RESTful API qua fetch(), tự động xử lý Bearer Token và khung { success, message, data }.
     */
    async function request(endpoint, options = {}) {
        const url = endpoint.startsWith("http") ? endpoint : `${getBaseUrl()}${endpoint}`;
        const headers = {
            "Accept": "application/json",
            ...(options.headers || {})
        };

        if (options.body && !(options.body instanceof FormData)) {
            headers["Content-Type"] = "application/json";
        }

        const token = getToken();
        if (token) {
            headers["Authorization"] = `Bearer ${token}`;
        }

        const fetchOptions = {
            method: options.method || "GET",
            headers
        };

        if (options.body !== undefined) {
            fetchOptions.body = typeof options.body === "string" ? options.body : JSON.stringify(options.body);
        }

        let response;
        try {
            response = await fetch(url, fetchOptions);
        } catch (networkErr) {
            throw {
                status: 0,
                message: "Không thể kết nối tới máy chủ API (http://localhost:5080). Vui lòng kiểm tra LaptopStore.Api đã chạy chưa.",
                errors: []
            };
        }

        let payload = null;
        try {
            payload = await response.json();
        } catch {
            payload = { success: false, message: `Lỗi HTTP ${response.status}`, data: null };
        }

        if (!response.ok || !payload || payload.success === false) {
            const detailErrors = payload?.data?.errors || [];
            const fullMessage = detailErrors.length > 0
                ? `${payload.message} (${detailErrors.join(" ")})`
                : (payload?.message || `Yêu cầu thất bại (${response.status})`);

            if (response.status === 401 && !endpoint.includes("/api/auth/login")) {
                clearSession();
            }

            throw {
                status: response.status,
                message: fullMessage,
                errors: detailErrors,
                raw: payload
            };
        }

        return payload;
    }

    function requireAuth(adminOnly = false) {
        if (!isLoggedIn()) {
            const returnUrl = encodeURIComponent(window.location.pathname + window.location.search);
            window.location.href = `/Account/Login?returnUrl=${returnUrl}`;
            return false;
        }
        if (adminOnly && !isAdmin()) {
            showToast("Khu vực này chỉ dành cho Quản trị viên (ADMIN).", "error");
            setTimeout(() => { window.location.href = "/"; }, 1000);
            return false;
        }
        return true;
    }

    async function refreshCartBadge() {
        const badge = document.getElementById("navCartBadge");
        if (!badge) return;

        if (!isLoggedIn()) {
            badge.classList.add("d-none");
            badge.textContent = "0";
            return;
        }

        try {
            const res = await request("/api/cart");
            const count = res.data?.totalItems || 0;
            badge.textContent = count;
            badge.classList.toggle("d-none", count <= 0);
        } catch {
            badge.classList.add("d-none");
        }
    }

    function refreshNavbar() {
        const guestArea = document.getElementById("navGuestArea");
        const userArea = document.getElementById("navUserArea");
        const userNameEl = document.getElementById("navUserName");
        const roleBadge = document.getElementById("navUserRoleBadge");
        const adminDropdown = document.getElementById("navAdminDropdown");
        const myOrdersItem = document.getElementById("navMyOrdersItem");

        const user = getUser();
        if (isLoggedIn() && user) {
            guestArea?.classList.add("d-none");
            userArea?.classList.remove("d-none");
            myOrdersItem?.classList.remove("d-none");
            if (userNameEl) userNameEl.textContent = user.fullName || user.email;
            if (roleBadge) roleBadge.classList.toggle("d-none", user.role !== "ADMIN");
            if (adminDropdown) adminDropdown.classList.toggle("d-none", user.role !== "ADMIN");
            refreshCartBadge();
        } else {
            guestArea?.classList.remove("d-none");
            userArea?.classList.add("d-none");
            myOrdersItem?.classList.add("d-none");
            adminDropdown?.classList.add("d-none");
            refreshCartBadge();
        }
    }

    async function addToCartQuick(productId, quantity = 1) {
        if (!isLoggedIn()) {
            showToast("Vui lòng đăng nhập để thêm laptop vào giỏ hàng.", "warning");
            setTimeout(() => {
                window.location.href = `/Account/Login?returnUrl=${encodeURIComponent(window.location.pathname)}`;
            }, 900);
            return false;
        }
        try {
            const res = await request("/api/cart/items", {
                method: "POST",
                body: { productId: Number(productId), quantity: Number(quantity) }
            });
            showToast(res.message || "Đã thêm laptop vào giỏ hàng!");
            await refreshCartBadge();
            return true;
        } catch (err) {
            showToast(err.message || "Không thể thêm vào giỏ hàng.", "error");
            return false;
        }
    }

    function renderProductCard(p) {
        const img = escapeHtml(p.imageUrl || "https://placehold.co/600x400/0f172a/38bdf8?text=Laptop");
        const stockBadge = p.stock <= 0
            ? `<span class="badge bg-danger position-absolute top-0 end-0 m-2">Hết hàng</span>`
            : p.stock <= 3
            ? `<span class="badge bg-warning text-dark position-absolute top-0 end-0 m-2">Chỉ còn ${p.stock} máy</span>`
            : `<span class="badge bg-success bg-opacity-75 position-absolute top-0 end-0 m-2">Sẵn hàng (${p.stock})</span>`;

        const addBtnDisabled = p.stock <= 0 ? "disabled" : "";

        return `
            <div class="col-md-6 col-xl-4">
                <div class="product-card h-100 d-flex flex-column">
                    <a href="/Products/Detail/${p.id}" class="product-img-wrap text-decoration-none">
                        <img src="${img}" alt="${escapeHtml(p.name)}" loading="lazy" />
                        <span class="badge bg-dark bg-opacity-75 position-absolute top-0 start-0 m-2">${escapeHtml(p.brand)}</span>
                        ${stockBadge}
                    </a>
                    <div class="p-3 d-flex flex-column flex-grow-1">
                        <a href="/Products/Detail/${p.id}" class="text-decoration-none text-dark fw-bold mb-2 line-clamp-2">
                            ${escapeHtml(p.name)}
                        </a>
                        <div class="d-flex flex-wrap gap-1 mb-3">
                            <span class="spec-pill"><i class="bi bi-cpu"></i>${escapeHtml(p.cpu)}</span>
                            <span class="spec-pill"><i class="bi bi-memory"></i>${escapeHtml(p.ram)}</span>
                            <span class="spec-pill"><i class="bi bi-device-ssd"></i>${escapeHtml(p.storage)}</span>
                            <span class="spec-pill"><i class="bi bi-gpu-card"></i>${escapeHtml(p.gpu)}</span>
                        </div>
                        <div class="mt-auto pt-2 border-top d-flex align-items-center justify-content-between">
                            <div class="price-tag">${formatVnd(p.price)}</div>
                            <div class="d-flex gap-1">
                                <a href="/Products/Detail/${p.id}" class="btn btn-sm btn-outline-secondary" title="Xem chi tiết">
                                    <i class="bi bi-eye"></i>
                                </a>
                                <button type="button" class="btn btn-sm btn-primary" ${addBtnDisabled}
                                        onclick="ApiClient.addToCartQuick(${p.id}, 1)">
                                    <i class="bi bi-cart-plus me-1"></i>Thêm giỏ
                                </button>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        `;
    }

    document.addEventListener("DOMContentLoaded", () => {
        refreshNavbar();

        const logoutBtn = document.getElementById("btnLogout");
        logoutBtn?.addEventListener("click", () => {
            clearSession();
            showToast("Đã đăng xuất tài khoản.", "info");
            setTimeout(() => { window.location.href = "/"; }, 500);
        });

        const searchForm = document.getElementById("headerSearchForm");
        searchForm?.addEventListener("submit", (e) => {
            e.preventDefault();
            const kw = document.getElementById("headerSearchInput")?.value?.trim() || "";
            window.location.href = kw ? `/Products?keyword=${encodeURIComponent(kw)}` : "/Products";
        });
    });

    return {
        getBaseUrl,
        getToken,
        getUser,
        setSession,
        updateStoredUser,
        clearSession,
        isLoggedIn,
        isAdmin,
        escapeHtml,
        formatVnd,
        formatDate,
        getStatusBadgeHtml,
        showToast,
        request,
        requireAuth,
        refreshCartBadge,
        refreshNavbar,
        addToCartQuick,
        renderProductCard
    };
})();
