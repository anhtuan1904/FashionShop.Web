// main.js - File chính để khởi tạo toàn bộ ứng dụng homepage

import { CONFIG } from './config.js';
import { DOMElements } from './dom-elements.js';
import { AppState } from './state.js';
import { BannerManager } from './banner-manager.js';
import { MegaMenuManager } from './mega-menu-manager.js';
import { EventHandlers } from './event-handlers.js';

/**
 * Khởi tạo ứng dụng homepage
 */
class HomepageApp {
    constructor() {
        this.dom = null;
        this.state = null;
        this.bannerManager = null;
        this.megaMenuManager = null;
        this.eventHandlers = null;
    }

    /**
     * Khởi tạo tất cả các components
     */
    initialize() {
        console.log("Khởi tạo Homepage App...");

        // 1. Khởi tạo DOM elements
        this.dom = new DOMElements();

        // 2. Khởi tạo state
        this.state = new AppState();

        // 3. Khởi tạo banner manager
        this.bannerManager = new BannerManager(this.dom, this.state);

        // 4. Khởi tạo mega menu manager
        this.megaMenuManager = new MegaMenuManager(this.dom, this.state, this.bannerManager);

        // 5. Khởi tạo event handlers
        this.eventHandlers = new EventHandlers(
            this.dom,
            this.state,
            this.megaMenuManager,
            this.bannerManager
        );

        // 6. Gắn tất cả event handlers
        this.eventHandlers.initialize();

        // 7. Tải nội dung danh mục mặc định
        this.loadDefaultCategory();

        console.log("Homepage App đã được khởi tạo thành công!");
    }

    /**
     * Tải danh mục mặc định khi trang load
     */
    loadDefaultCategory() {
        const defaultCategory = CONFIG.DEFAULT_CATEGORY;

        this.state.setActiveCategory(defaultCategory);
        this.dom.categoryTabs.removeClass('active-tab');
        $(`[data-category-target="${defaultCategory}"]`).addClass('active-tab');

        this.megaMenuManager.loadMainCategoryContent(defaultCategory, 'horizontal', 'left');

        console.log(`Đã tải danh mục mặc định: ${defaultCategory}`);
    }

    /**
     * Reset toàn bộ ứng dụng
     */
    reset() {
        console.log("Reset Homepage App...");

        this.state.reset();
        this.megaMenuManager.closeMegaMenu();
        this.loadDefaultCategory();
    }
}

// Khởi tạo ứng dụng khi document ready
$(document).ready(function () {
    const app = new HomepageApp();
    app.initialize();

    // Expose app instance to global scope (optional, for debugging)
    window.homepageApp = app;
});