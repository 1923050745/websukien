// shared.js

// --- Sidebar Injection ---
const renderSidebar = (activeItem) => {
    const sidebarHtml = `
        <div class="brand">
            <i class="fa-solid fa-layer-group"></i>
            <span>NexEvent</span>
        </div>
        <nav class="nav-menu">
            <a href="/" class="nav-item ${activeItem === 'dashboard' ? 'active' : ''}">
                <i class="fa-solid fa-house"></i>
                <span>Dashboard</span>
            </a>
            <a href="/categories.html" class="nav-item ${activeItem === 'categories' ? 'active' : ''}">
                <i class="fa-solid fa-tags"></i>
                <span>Categories</span>
            </a>
            <a href="#" class="nav-item ${activeItem === 'attendees' ? 'active' : ''}">
                <i class="fa-solid fa-users"></i>
                <span>Attendees</span>
            </a>
            <a href="#" class="nav-item ${activeItem === 'analytics' ? 'active' : ''}">
                <i class="fa-solid fa-chart-pie"></i>
                <span>Analytics</span>
            </a>
            <a href="#" class="nav-item ${activeItem === 'settings' ? 'active' : ''}">
                <i class="fa-solid fa-gear"></i>
                <span>Settings</span>
            </a>
        </nav>
    `;
    
    const sidebarElement = document.querySelector('.sidebar');
    if (sidebarElement) {
        sidebarElement.innerHTML = sidebarHtml;
    }
};

// --- Toast Notifications ---
const showToast = (type, title, message) => {
    let container = document.querySelector('.toast-container');
    if (!container) {
        container = document.createElement('div');
        container.className = 'toast-container';
        document.body.appendChild(container);
    }

    const toast = document.createElement('div');
    toast.className = `toast toast-${type}`;
    
    const icon = type === 'success' ? 'fa-check-circle' : 'fa-triangle-exclamation';
    
    toast.innerHTML = `
        <i class="fa-solid ${icon} fa-xl"></i>
        <div class="toast-content">
            <span class="toast-title">${title}</span>
            <span class="toast-message">${message}</span>
        </div>
    `;

    container.appendChild(toast);

    // Trigger animation
    setTimeout(() => toast.classList.add('show'), 10);

    // Remove after 3 seconds
    setTimeout(() => {
        toast.classList.remove('show');
        setTimeout(() => toast.remove(), 300);
    }, 3000);
};

// --- Formatting Utils ---
const formatDate = (dateString) => {
    if(!dateString) return 'N/A';
    const options = { year: 'numeric', month: 'short', day: 'numeric', hour: '2-digit', minute: '2-digit' };
    return new Date(dateString).toLocaleDateString('en-US', options);
};

const getStatusClass = (status) => {
    const s = status ? status.toLowerCase() : 'draft';
    if (s === 'published') return 'status-published';
    if (s === 'completed') return 'status-upcoming'; // Reusing the blue color for completed
    if (s === 'cancelled') return 'status-cancelled';
    return 'status-draft';
};
