// mega-menu-manager.js - Quản lý mega menu

import { CONFIG } from './config.js';
import { APIService } from './api-service.js';
import { MenuBuilder } from './menu-builder.js';

export class MegaMenuManager {
    constructor(domElements, appState, bannerManager) {
        this.dom = domElements;
        this.state = appState;
        this.bannerManager = bannerManager;
    }

    /**
     * Hiển thị chi tiết mục con
     */
    displaySubCategoryDetails(subCategoryIdLevel1, subCategoryNameLevel1, parentCategorySlug) {
        console.log("displaySubCategoryDetails called for ID:", subCategoryIdLevel1, "Name:", subCategoryNameLevel1);

        this.dom.subCategoryItemsContainer.empty();

        if (!this.state.currentMegaMenuData || !this.state.currentMegaMenuData.subCategories) {
            console.error("Không có dữ liệu mega menu để hiển thị chi tiết mục con.");
            this.dom.subCategoryItemsContainer.html('<div class="text-center p-4 text-danger">Lỗi: Không có dữ liệu menu.</div>');
            return;
        }

        // Tìm mục con cấp 1 tương ứng
        const targetSubCategoryLevel1 = this.state.currentMegaMenuData.subCategories
            .find(subCat => subCat.id === parseInt(subCategoryIdLevel1));

        console.log("targetSubCategoryLevel1 object found:", targetSubCategoryLevel1);

        if (!targetSubCategoryLevel1) {
            console.error("Không tìm thấy mục con cấp 1 với ID:", subCategoryIdLevel1);
            this.dom.subCategoryItemsContainer.html('<div class="text-center p-4 text-muted">Không tìm thấy danh mục con này.</div>');
            return;
        }

        // Cập nhật trạng thái
        this.state.setActiveSubCategory(subCategoryIdLevel1);
        this.state.setLastActiveSubCategory(parentCategorySlug, subCategoryIdLevel1);

        // Ẩn vùng nội dung chính và hiển thị vùng chi tiết mục con
        this.dom.mainMegaMenuContentWrapper.removeClass('is-active');
        this.dom.subCategoryDetailSection.addClass('is-active');
        this.dom.mainMegaMenuDropdown.find('.dropdown-menu').addClass('sub-category-active');

        this.dom.subCategoryBackText.text((subCategoryNameLevel1 || '').toUpperCase());
        this.dom.backButton.data('main-category', parentCategorySlug);

        // Xây dựng nội dung
        const $contentContainer = MenuBuilder.buildSubCategoryContent(targetSubCategoryLevel1);

        console.log("Content to be appended to subCategoryItemsContainer:", $contentContainer.html());

        // Chèn nội dung vào container
        this.dom.subCategoryItemsContainer.append($contentContainer.children());

        // Gắn lại sự kiện click
        this.attachSubCategoryLevel2ClickEvent();
    }

    /**
     * Gắn sự kiện click cho mục con cấp 2
     */
    attachSubCategoryLevel2ClickEvent() {
        this.dom.subCategoryItemsContainer.off('click', '.sub-category-level-2');
        this.dom.subCategoryItemsContainer.on('click', '.sub-category-level-2', function (e) {
            e.preventDefault();
            const subCategoryId = $(this).data('sub-category-id');

            if (subCategoryId) {
                window.location.href = `/Product/ProductList?categoryId=${subCategoryId}`;
            }
        });

        // Sự kiện click cho sản phẩm trực tiếp
        this.dom.subCategoryItemsContainer.off('click', '.product-item-link');
        this.dom.subCategoryItemsContainer.on('click', '.product-item-link', function (e) {
            e.preventDefault();
            const productLink = $(this).attr('href');
            if (productLink && productLink !== '#') {
                window.location.href = productLink;
            }
        });
    }

    /**
     * Tải nội dung danh mục chính
     */
    async loadMainCategoryContent(categorySlug, bannerAnimType = 'horizontal', bannerDirection = 'left') {
        try {
            // Chuẩn bị UI
            this.dom.dynamicCategoryContent.empty();
            this.dom.dynamicCategoryContent.removeClass('content-transition-in');
            this.dom.hideCarouselControls();

            // Gọi API
            const data = await APIService.getMegaMenuData(categorySlug);

            this.state.setCurrentMegaMenuData(data);

            if (data) {
                // Xử lý banners
                this.state.setCurrentBanners(data.mainCarouselBanners);
                this.bannerManager.initializeFirstBanner(data.mainCarouselBanners);

                // Xử lý sub categories
                if (data.subCategories && data.subCategories.length > 0) {
                    const generatedHtml = MenuBuilder.buildMegaMenuHtml(data, categorySlug);
                    this.dom.dynamicCategoryContent.html(generatedHtml);
                    this.dom.dynamicCategoryContent.addClass('content-transition-in');

                    // Kiểm tra xem có mục con đã được xem trước đó không
                    const previouslyActiveSubCategorySlug = this.state.getLastActiveSubCategory(categorySlug);

                    if (previouslyActiveSubCategorySlug) {
                        const targetSubCategory = data.subCategories
                            .find(subCat => subCat.id === parseInt(previouslyActiveSubCategorySlug));

                        if (targetSubCategory) {
                            this.displaySubCategoryDetails(
                                previouslyActiveSubCategorySlug,
                                targetSubCategory.name,
                                categorySlug
                            );
                        } else {
                            this.showMainContent();
                        }
                    } else {
                        this.showMainContent();
                    }
                } else {
                    this.showNoDataMessage();
                }
            } else {
                this.showNoDataMessage();
            }
        } catch (error) {
            this.showErrorMessage();
        }
    }

    /**
     * Hiển thị nội dung chính
     */
    showMainContent() {
        this.dom.mainMegaMenuContentWrapper.addClass('is-active');
        this.dom.subCategoryDetailSection.removeClass('is-active');
        this.dom.mainMegaMenuDropdown.find('.dropdown-menu').removeClass('sub-category-active');
        this.state.setActiveSubCategory(null);
    }

    /**
     * Hiển thị thông báo không có dữ liệu
     */
    showNoDataMessage() {
        this.dom.dynamicCategoryContent.html('<div class="text-center p-4 text-muted">Không có dữ liệu cho danh mục này.</div>');
        this.dom.dynamicCategoryContent.removeClass('content-transition-in');
        this.showMainContent();
        this.dom.hideCarouselControls();
    }

    /**
     * Hiển thị thông báo lỗi
     */
    showErrorMessage() {
        this.dom.dynamicCategoryContent.html('<div class="text-center p-4 text-danger">Không thể tải nội dung danh mục. Vui lòng thử lại sau.</div>');
        this.dom.dynamicCategoryContent.removeClass('content-transition-in');
        this.showMainContent();
        this.dom.hideCarouselControls();
    }

    /**
     * Đóng mega menu
     */
    closeMegaMenu() {
        this.dom.mainMegaMenuDropdown.removeClass('show');
        this.dom.navbarDropdownMenuLink.attr('aria-expanded', 'false');
        this.dom.mainMegaMenuDropdown.find('.dropdown-menu').removeClass('show');
        this.dom.mainNavbar.removeClass('menu-active');
        this.dom.closeMegaMenuBtn.hide();
        this.dom.dynamicCategoryContent.removeClass('content-transition-in');
        this.dom.hideCarouselControls();

        this.dom.subCategoryDetailSection.removeClass('is-active');
        this.dom.mainMegaMenuContentWrapper.addClass('is-active');
        this.dom.mainMegaMenuDropdown.find('.dropdown-menu').removeClass('sub-category-active');
    }

    /**
     * Mở mega menu
     */
    openMegaMenu() {
        this.dom.mainMegaMenuDropdown.addClass('show');
        this.dom.navbarDropdownMenuLink.attr('aria-expanded', 'true');
        this.dom.mainMegaMenuDropdown.find('.dropdown-menu').addClass('show');
        this.dom.mainNavbar.addClass('menu-active');
        this.dom.closeMegaMenuBtn.show();
    }

    /**
     * Quay lại trang chính từ chi tiết mục con
     */
    backToMainMenu(mainCategory) {
        this.dom.subCategoryDetailSection.removeClass('is-active');
        this.dom.mainMegaMenuContentWrapper.addClass('is-active');
        this.dom.mainMegaMenuDropdown.find('.dropdown-menu').removeClass('sub-category-active');

        this.dom.dynamicCategoryContent.removeClass('content-transition-in');
        void this.dom.dynamicCategoryContent[0].offsetWidth;
        this.dom.dynamicCategoryContent.addClass('content-transition-in');

        if (mainCategory && this.state.currentMegaMenuData && this.state.currentMegaMenuData.subCategories) {
            const generatedHtml = MenuBuilder.buildMegaMenuHtml(this.state.currentMegaMenuData, mainCategory);
            this.dom.dynamicCategoryContent.html(generatedHtml);
            this.dom.dynamicCategoryContent.addClass('content-transition-in');

            this.dom.categoryTabs.removeClass('active-tab');
            $(`[data-category-target="${mainCategory}"]`).addClass('active-tab');

            this.state.setActiveCategory(mainCategory);
            this.state.setActiveSubCategory(null);
            this.state.setLastActiveSubCategory(mainCategory, null);

            // Reset banner về đầu tiên
            this.bannerManager.initializeFirstBanner(this.state.currentMainCarouselBanners);
            this.dom.hideCarouselControls();
        } else {
            this.closeMegaMenu();
        }
    }
}