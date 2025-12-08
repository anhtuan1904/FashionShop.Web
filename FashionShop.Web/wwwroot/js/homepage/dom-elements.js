// dom-elements.js - Quản lý các phần tử DOM

export class DOMElements {
    constructor() {
        this.initializeElements();
    }

    initializeElements() {
        // Mega Menu
        this.mainMegaMenuDropdown = $('#mainMegaMenuDropdown');
        this.dynamicCategoryContent = $('#dynamic-category-content');
        this.categoryTabs = $('.category-tab');
        this.closeMegaMenuBtn = $('.btn-close-mega-menu');
        this.navbarDropdownMenuLink = $('#navbarDropdownMenuLink');
        this.mainNavbar = $('#mainNavbar');
        this.mainMegaMenuContentWrapper = $('#main-mega-menu-content-wrapper');

        // Sub Category
        this.subCategoryDetailSection = $('#sub-category-detail-section');
        this.subCategoryItemsContainer = $('#sub-category-items-container');
        this.subCategoryBackText = $('#sub-category-back-text');
        this.backButton = $('#backButton');

        // Banner và Carousel
        this.dynamicBannerArea = $('#dynamic-banner-area');
        this.mainCarousel = $('#mainCarousel');

        // Banner Caption Elements
        this.bannerTitle = $('#banner-title');
        this.bannerSubtitle = $('#banner-subtitle');
        this.bannerDescription = $('#banner-description');
        this.bannerPrice = $('#banner-price');
        this.bannerNewArrivalTag = $('#banner-new-arrival-tag');
        this.bannerCtaButton = $('#banner-cta-button');

        // Bottom Navigation
        this.bottomNavIcons = $('.bottom-nav-icons .nav-icon-circle');

        // Tạo các nút điều hướng carousel
        this.createCarouselControls();
    }

    createCarouselControls() {
        this.carouselPrevBtn = $('<button class="carousel-control-custom carousel-control-prev-custom" type="button"><i class="ph ph-caret-left"></i></button>');
        this.carouselNextBtn = $('<button class="carousel-control-custom carousel-control-next-custom" type="button"><i class="ph ph-caret-right"></i></button>');
        this.carouselIndicators = $('<div class="carousel-indicators-custom"></div>');

        this.dynamicBannerArea.append(this.carouselPrevBtn, this.carouselNextBtn, this.carouselIndicators);

        // Ẩn các nút điều hướng ngay từ đầu
        this.carouselPrevBtn.hide();
        this.carouselNextBtn.hide();
    }

    showCarouselControls() {
        this.carouselPrevBtn.show();
        this.carouselNextBtn.show();
    }

    hideCarouselControls() {
        this.carouselPrevBtn.hide();
        this.carouselNextBtn.hide();
        this.carouselIndicators.empty();
    }
}