// event-handlers.js - Xử lý các sự kiện

import { CONFIG } from './config.js';

export class EventHandlers {
    constructor(domElements, appState, megaMenuManager, bannerManager) {
        this.dom = domElements;
        this.state = appState;
        this.megaMenu = megaMenuManager;
        this.banner = bannerManager;
    }

    /**
     * Khởi tạo tất cả event handlers
     */
    initialize() {
        this.setupCategoryTabEvents();
        this.setupMenuCloseEvents();
        this.setupSubCategoryEvents();
        this.setupBackButtonEvent();
        this.setupCarouselEvents();
        this.setupBottomNavEvents();
    }

    /**
     * Xử lý sự kiện hover cho category tabs
     */
    setupCategoryTabEvents() {
        // Sự kiện mouseenter cho navbar
        this.dom.mainNavbar.on('mouseenter', () => {
            this.state.setMouseInMenuArea(true);
            this.cancelCloseMenuTimer();
        });

        this.dom.mainMegaMenuDropdown.on('mouseenter', () => {
            this.state.setMouseInMenuArea(true);
            this.cancelCloseMenuTimer();
        });

        // Sự kiện mouseenter cho category tabs
        this.dom.categoryTabs.on('mouseenter', (e) => {
            this.state.setMouseInMenuArea(true);
            this.cancelCloseMenuTimer();

            const $target = $(e.currentTarget);
            const targetCategory = $target.data('category-target');

            let slideDirection = 'left';
            const animationType = 'horizontal';

            // Xác định hướng trượt dựa trên thứ tự danh mục
            if (this.state.activeCategory && targetCategory) {
                const currentIndex = CONFIG.CATEGORY_ORDER.indexOf(this.state.activeCategory);
                const targetIndex = CONFIG.CATEGORY_ORDER.indexOf(targetCategory);

                if (targetIndex > currentIndex) {
                    slideDirection = 'left';
                } else if (targetIndex < currentIndex) {
                    slideDirection = 'right';
                }
            }

            if (this.state.activeCategory !== targetCategory) {
                this.dom.categoryTabs.removeClass('active-tab');
                $target.addClass('active-tab');

                this.state.setActiveCategory(targetCategory);
                this.state.setActiveSubCategory(null);
                this.megaMenu.loadMainCategoryContent(targetCategory, animationType, slideDirection);
            } else {
                // Nếu đã có mục con active, hiển thị lại chi tiết
                if (this.state.activeSubCategorySlug) {
                    const currentSubCategory = this.state.currentMegaMenuData.subCategories
                        .find(subCat => subCat.id === parseInt(this.state.activeSubCategorySlug));

                    if (currentSubCategory) {
                        this.megaMenu.displaySubCategoryDetails(
                            this.state.activeSubCategorySlug,
                            currentSubCategory.name,
                            this.state.activeCategory
                        );
                    } else {
                        this.megaMenu.showMainContent();
                    }
                } else {
                    this.megaMenu.showMainContent();
                }
            }

            this.megaMenu.openMegaMenu();
        });

        // Sự kiện mouseleave
        this.dom.mainNavbar.on('mouseleave', (e) => {
            if (!$(e.relatedTarget).closest('#mainMegaMenuDropdown').length &&
                !$(e.relatedTarget).closest('.category-tab').length) {
                this.state.setMouseInMenuArea(false);
                this.startCloseMenuTimer();
            }
        });

        this.dom.mainMegaMenuDropdown.on('mouseleave', (e) => {
            if (!$(e.relatedTarget).closest('#mainNavbar').length &&
                !$(e.relatedTarget).closest('.category-tab').length) {
                this.state.setMouseInMenuArea(false);
                this.startCloseMenuTimer();
            }
        });
    }

    /**
     * Xử lý sự kiện đóng menu
     */
    setupMenuCloseEvents() {
        // Nút đóng
        this.dom.closeMegaMenuBtn.on('click', () => {
            this.megaMenu.closeMegaMenu();
        });

        // Click bên ngoài menu
        $(document).on('click', (e) => {
            const isClickInsideMegaMenu = this.dom.mainMegaMenuDropdown.is(e.target) ||
                this.dom.mainMegaMenuDropdown.has(e.target).length > 0;
            const isClickOnCategoryTab = this.dom.categoryTabs.is(e.target) ||
                this.dom.categoryTabs.has(e.target).length > 0;
            const isClickOnCloseBtn = this.dom.closeMegaMenuBtn.is(e.target) ||
                this.dom.closeMegaMenuBtn.has(e.target).length > 0;

            if (!isClickInsideMegaMenu && !isClickOnCategoryTab && !isClickOnCloseBtn) {
                this.megaMenu.closeMegaMenu();
            }
        });
    }

    /**
     * Xử lý sự kiện click cho sub categories
     */
    setupSubCategoryEvents() {
        // Click vào mục con cấp 1
        $(document).on('click', '.sub-category-level-1', (e) => {
            e.preventDefault();
            const $target = $(e.currentTarget);
            const parentCategorySlug = $target.data('parent-category-slug');
            const subCategoryIdLevel1 = $target.data('sub-category-id-level1');
            const subCategoryNameLevel1 = $target.data('sub-category-name-level1');

            this.megaMenu.displaySubCategoryDetails(
                subCategoryIdLevel1,
                subCategoryNameLevel1,
                parentCategorySlug
            );
        });
    }

    /**
     * Xử lý sự kiện nút quay lại
     */
    setupBackButtonEvent() {
        this.dom.backButton.on('click', (e) => {
            e.preventDefault();
            const mainCategory = $(e.currentTarget).data('main-category');
            this.megaMenu.backToMainMenu(mainCategory);
        });
    }

    /**
     * Xử lý sự kiện carousel
     */
    setupCarouselEvents() {
        // Nút prev/next
        this.dom.carouselPrevBtn.on('click', () => {
            this.banner.navigateCarousel('prev', 'click');
        });

        this.dom.carouselNextBtn.on('click', () => {
            this.banner.navigateCarousel('next', 'click');
        });

        // Indicators (dots)
        this.dom.carouselIndicators.on('click', 'button', (e) => {
            const slideTo = $(e.currentTarget).index();
            if (slideTo !== this.state.currentBannerIndex) {
                const nextBanner = this.state.getBannerAtIndex(slideTo);
                const slideDirection = (slideTo > this.state.currentBannerIndex) ? 'left' : 'right';

                this.banner.updateBanner(nextBanner.imagePath, nextBanner, 'horizontal', slideDirection);
                this.state.currentBannerIndex = slideTo;
                this.banner.updateCarouselIndicators(this.state.getTotalBanners(), slideTo);
            }
        });

        // Cuộn chuột
        this.dom.dynamicBannerArea.on('wheel', (e) => {
            e.preventDefault();

            if (this.state.isScrolling) {
                return;
            }

            this.state.setScrolling(true);
            const delta = e.originalEvent.deltaY;

            if (delta > 0) {
                this.banner.navigateCarousel('next', 'scroll');
            } else if (delta < 0) {
                this.banner.navigateCarousel('prev', 'scroll');
            }

            setTimeout(() => {
                this.state.setScrolling(false);
            }, CONFIG.SCROLL_DEBOUNCE_TIME);
        });
    }

    /**
     * Xử lý sự kiện bottom navigation
     */
    setupBottomNavEvents() {
        this.dom.bottomNavIcons.on('click', (e) => {
            const href = $(e.currentTarget).attr('href');

            // Cập nhật trạng thái active
            this.dom.bottomNavIcons.removeClass('active');
            $(e.currentTarget).addClass('active');

            // Xử lý các trường hợp đặc biệt
            if (href === '#') {
                e.preventDefault();
                console.log("Điều hướng đến trang chủ, mục 'Nữ'.");
                window.location.href = '/?category=nu';
            } else if (href === '/Search') {
                e.preventDefault();
                console.log("Nút tìm kiếm được nhấn.");
                this.openSearchModal();
            } else {
                console.log("Điều hướng đến trang:", href);
            }
        });
    }

    /**
     * Hàm placeholder cho chức năng tìm kiếm
     */
    openSearchModal() {
        console.log("Mở modal tìm kiếm...");
        // Logic tìm kiếm sẽ được thêm sau
    }

    /**
     * Bắt đầu timer để đóng menu
     */
    startCloseMenuTimer() {
        this.state.setCloseMenuTimeout(() => {
            if (!this.state.isMouseInMenuArea) {
                this.megaMenu.closeMegaMenu();
            }
        }, CONFIG.MENU_CLOSE_DELAY);
    }

    /**
     * Hủy timer đóng menu
     */
    cancelCloseMenuTimer() {
        this.state.clearCloseMenuTimeout();
    }
}