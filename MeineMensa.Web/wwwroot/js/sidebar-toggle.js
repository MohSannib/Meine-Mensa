document.addEventListener('DOMContentLoaded', () => {
    const wrapper = document.getElementById('wrapper');
    const pageContent = document.getElementById('page-content-wrapper');
    const sidebarToggle = document.getElementById('sidebarToggle');
    const sidebarWidth = 250; // fixed width of sidebar
    const isRTL = document.documentElement.dir === "rtl";

    const adjustContent = () => {
        if (!pageContent) return;

        const isToggled = wrapper.classList.contains('toggled');
        const isMobile = window.innerWidth <= 768;

        // Reset margins
        pageContent.style.marginLeft = '';
        pageContent.style.marginRight = '';

        if (isMobile) {
            if (isRTL) pageContent.style.marginRight = isToggled ? `${sidebarWidth}px` : '0';
            else pageContent.style.marginLeft = isToggled ? `${sidebarWidth}px` : '0';
        } else {
            if (isRTL) pageContent.style.marginRight = isToggled ? '0' : `${sidebarWidth}px`;
            else pageContent.style.marginLeft = isToggled ? '0' : `${sidebarWidth}px`;
        }
    };

    // Initial adjustment
    adjustContent();

    // Toggle sidebar
    sidebarToggle?.addEventListener('click', () => {
        wrapper.classList.toggle('toggled');
        adjustContent();
    });

    // Adjust on window resize
    window.addEventListener('resize', adjustContent);
});
