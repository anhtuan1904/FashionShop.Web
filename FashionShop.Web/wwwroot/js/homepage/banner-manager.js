// banner-manager.js - Quản lý banner và carousel

import { CONFIG } from './config.js';

export class BannerManager {
    constructor(domElements, appState) {
        this.dom = domElements;
        this.state = appState;
    }

    /**
     * Cập nhật banner với hiệu ứng trượt
     */
    updateBanner(imageUrl, bannerData, animationType, direction) {
        const currentCarouselItem = this.dom.dynamicBannerArea.find('.carousel-item.active');

        // 1. Tạo carousel-item mới
        const newCarouselItem = $('<div class="carousel-item"></div>');
        newCarouselItem.css('background-image', `url('${imageUrl || CONFIG.DEFAULT_BANNER_PLACEHOLDER}')`);

        // 2. Tạo carousel-caption
        const newCarouselCaption = this.createBannerCaption(bannerData);
        newCarouselItem.append(newCarouselCaption);

        // 3. Xác định lớp CSS cho hiệu ứng
        const { newBannerStartClass, currentBannerEndClass } = this.getAnimationClasses(animationType, direction);

        // 4. Thêm banner mới vào DOM
        this.dom.dynamicBannerArea.append(newCarouselItem);
        newCarouselItem.addClass(newBannerStartClass);

        // Buộc trình duyệt reflow
        void newCarouselItem[0].offsetWidth;

        // 5. Bắt đầu animation
        currentCarouselItem.addClass(currentBannerEndClass);
        currentCarouselItem.removeClass('active');

        newCarouselItem.removeClass(newBannerStartClass);
        newCarouselItem.addClass('active');

        // 6. Loại bỏ banner cũ sau animation
        currentCarouselItem.one('transitionend', function () {
            $(this).remove();
        });
    }

    /**
     * Tạo HTML cho carousel caption
     */
    createBannerCaption(bannerData) {
        const caption = $(`
            <div class="carousel-caption">
                <span id="banner-new-arrival-tag" class="new-arrival-tag" style="display: none;">Hàng mới về</span>
                <h5 id="banner-title" style="display: none;"></h5>
                <p id="banner-subtitle" style="display: none;"></p>
                <p id="banner-description" style="display: none;"></p>
                <p id="banner-price" class="price-text" style="display: none;"></p>
                <a id="banner-cta-button" class="btn btn-primary" href="#" style="display: none;"></a>
            </div>
        `);

        if (bannerData && bannerData.title) {
            caption.addClass('show-content-bg');
            caption.find('#banner-title').text(bannerData.title || '').toggle(!!bannerData.title);
            caption.find('#banner-subtitle').text(bannerData.subtitle || '').toggle(!!bannerData.subtitle);
            caption.find('#banner-description').text(bannerData.description || '').toggle(!!bannerData.description);
            caption.find('#banner-price')
                .text((bannerData.price !== null && bannerData.price !== undefined)
                    ? `Giá: ${bannerData.price.toLocaleString('vi-VN')} VNĐ`
                    : '')
                .toggle(bannerData.price !== null && bannerData.price !== undefined);
            caption.find('#banner-new-arrival-tag').toggle(!!bannerData.isNewArrival);
            caption.find('#banner-cta-button')
                .text(bannerData.callToActionText || '')
                .attr('href', bannerData.callToActionUrl || '#')
                .toggle(!!(bannerData.callToActionText && bannerData.callToActionUrl));
        } else {
            caption.removeClass('show-content-bg');
            caption.find('#banner-title, #banner-subtitle, #banner-description, #banner-price, #banner-cta-button').empty().hide();
            caption.find('#banner-new-arrival-tag').hide();
        }

        return caption;
    }

    /**
     * Xác định các lớp CSS cho animation
     */
    getAnimationClasses(animationType, direction) {
        let newBannerStartClass = '';
        let currentBannerEndClass = '';

        if (animationType === 'horizontal') {
            if (direction === 'left') {
                newBannerStartClass = 'from-right';
                currentBannerEndClass = 'to-left';
            } else {
                newBannerStartClass = 'from-left';
                currentBannerEndClass = 'to-right';
            }
        } else if (animationType === 'vertical') {
            if (direction === 'down') {
                newBannerStartClass = 'from-bottom';
                currentBannerEndClass = 'to-top';
            } else {
                newBannerStartClass = 'from-top';
                currentBannerEndClass = 'to-bottom';
            }
        }

        return { newBannerStartClass, currentBannerEndClass };
    }

    /**
     * Cập nhật indicators của carousel
     */
    updateCarouselIndicators(totalBanners, activeIndex) {
        this.dom.carouselIndicators.empty();
        for (let i = 0; i < totalBanners; i++) {
            const indicatorBtn = $(`<button type="button" aria-label="Slide ${i + 1}"></button>`);
            if (i === activeIndex) {
                indicatorBtn.addClass('active').attr('aria-current', 'true');
            }
            this.dom.carouselIndicators.append(indicatorBtn);
        }
    }

    /**
     * Điều hướng carousel
     */
    navigateCarousel(direction, triggerType = 'click') {
        const totalBanners = this.state.getTotalBanners();

        if (totalBanners === 0) {
            console.warn("navigateCarousel: Không có banner nào để chuyển đổi.");
            return;
        }

        let newIndex = this.state.currentBannerIndex;

        if (direction === 'next') {
            newIndex = (this.state.currentBannerIndex + 1) % totalBanners;
        } else if (direction === 'prev') {
            newIndex = (this.state.currentBannerIndex - 1 + totalBanners) % totalBanners;
        }

        if (newIndex !== this.state.currentBannerIndex) {
            const nextBanner = this.state.getBannerAtIndex(newIndex);
            let slideDirection;
            let animationType;

            if (triggerType === 'scroll') {
                animationType = 'vertical';
                slideDirection = direction === 'next' ? 'down' : 'up';
            } else {
                animationType = 'horizontal';
                slideDirection = direction === 'next' ? 'left' : 'right';
            }

            this.updateBanner(nextBanner.imagePath, nextBanner, animationType, slideDirection);
            this.state.currentBannerIndex = newIndex;
            this.updateCarouselIndicators(totalBanners, newIndex);
        }
    }

    /**
     * Khởi tạo banner đầu tiên
     */
    initializeFirstBanner(banners) {
        this.dom.dynamicBannerArea.find('.carousel-item').remove();

        if (banners && banners.length > 0) {
            const firstBanner = banners[0];
            const initialBannerItem = $('<div class="carousel-item active"></div>');
            initialBannerItem.css('background-image', `url('${firstBanner.imagePath || CONFIG.DEFAULT_BANNER_PLACEHOLDER}')`);

            const initialCarouselCaption = this.createBannerCaption(firstBanner);
            initialBannerItem.append(initialCarouselCaption);

            this.dom.dynamicBannerArea.append(initialBannerItem);
            this.updateCarouselIndicators(banners.length, 0);
        } else {
            const placeholderBannerItem = $('<div class="carousel-item active"></div>');
            placeholderBannerItem.css('background-image', `url('${CONFIG.DEFAULT_BANNER_PLACEHOLDER}')`);
            this.dom.dynamicBannerArea.append(placeholderBannerItem);
            this.dom.hideCarouselControls();
        }
    }
}