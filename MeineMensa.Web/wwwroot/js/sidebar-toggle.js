// Sidebar toggle script
document.addEventListener('DOMContentLoaded', () => {
    const sidebarToggle = document.getElementById('sidebarToggle');
    const wrapper = document.getElementById('wrapper');
    const pageContent = document.getElementById('page-content-wrapper');
    const sidebarWidth = parseInt(getComputedStyle(document.documentElement).getPropertyValue('--sidebar-width')) || 250;

    if (sidebarToggle && wrapper && pageContent) {
        sidebarToggle.addEventListener('click', () => {
            wrapper.classList.toggle('toggled');

            // Adjust page content width dynamically
            const isToggled = wrapper.classList.contains('toggled');
            const isMobile = window.innerWidth <= 768;

            if (isMobile) {
                pageContent.style.marginLeft = isToggled ? `${sidebarWidth}px` : '0';
                pageContent.style.width = isToggled ? `calc(100% - ${sidebarWidth}px)` : '100%';
            } else {
                pageContent.style.marginLeft = isToggled ? '0' : `${sidebarWidth}px`;
                pageContent.style.width = isToggled ? '100%' : `calc(100% - ${sidebarWidth}px)`;
            }
        });

        // Optional: adjust on window resize
        window.addEventListener('resize', () => {
            const isToggled = wrapper.classList.contains('toggled');
            const isMobile = window.innerWidth <= 768;

            if (isMobile) {
                pageContent.style.marginLeft = isToggled ? `${sidebarWidth}px` : '0';
                pageContent.style.width = isToggled ? `calc(100% - ${sidebarWidth}px)` : '100%';
            } else {
                pageContent.style.marginLeft = isToggled ? '0' : `${sidebarWidth}px`;
                pageContent.style.width = isToggled ? '100%' : `calc(100% - ${sidebarWidth}px)`;
            }
        });
    }
});
