// state.js - Quản lý trạng thái ứng dụng

export class AppState {
    constructor() {
        this.activeCategory = null;
        this.activeSubCategorySlug = null;
        this.currentMegaMenuData = null;
        this.lastActiveSubCategoryPerMainCategory = {};
        this.closeMenuTimeout = null;
        this.currentBannerIndex = 0;
        this.currentMainCarouselBanners = [];
        this.isScrolling = false;
        this.isMouseInMenuArea = false;
    }

    setActiveCategory(categorySlug) {
        this.activeCategory = categorySlug;
    }

    setActiveSubCategory(subCategorySlug) {
        this.activeSubCategorySlug = subCategorySlug;
    }

    setCurrentMegaMenuData(data) {
        this.currentMegaMenuData = data;
    }

    setLastActiveSubCategory(mainCategory, subCategorySlug) {
        this.lastActiveSubCategoryPerMainCategory[mainCategory] = subCategorySlug;
    }

    getLastActiveSubCategory(mainCategory) {
        return this.lastActiveSubCategoryPerMainCategory[mainCategory];
    }

    setCurrentBanners(banners) {
        this.currentMainCarouselBanners = banners || [];
        this.currentBannerIndex = 0;
    }

    getBannerAtIndex(index) {
        return this.currentMainCarouselBanners[index];
    }

    getTotalBanners() {
        return this.currentMainCarouselBanners.length;
    }

    setMouseInMenuArea(value) {
        this.isMouseInMenuArea = value;
    }

    clearCloseMenuTimeout() {
        if (this.closeMenuTimeout) {
            clearTimeout(this.closeMenuTimeout);
            this.closeMenuTimeout = null;
        }
    }

    setCloseMenuTimeout(callback, delay) {
        this.clearCloseMenuTimeout();
        this.closeMenuTimeout = setTimeout(callback, delay);
    }

    setScrolling(value) {
        this.isScrolling = value;
    }

    reset() {
        this.activeCategory = null;
        this.activeSubCategorySlug = null;
        this.currentMegaMenuData = null;
        this.lastActiveSubCategoryPerMainCategory = {};
        this.currentBannerIndex = 0;
        this.currentMainCarouselBanners = [];
        this.clearCloseMenuTimeout();
    }
}