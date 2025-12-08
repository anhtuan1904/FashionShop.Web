// JavaScript cho các chức năng tương tác trên trang chủ

$(document).ready(function () {
    // Định nghĩa các biến jQuery toàn cục trong phạm vi document ready
    const mainMegaMenuDropdown = $('#mainMegaMenuDropdown'); // Phần tử dropdown chính của mega menu
    const dynamicCategoryContent = $('#dynamic-category-content'); // Vùng chứa nội dung danh mục động
    const categoryTabs = $('.category-tab'); // Các tab danh mục trên navbar (ví dụ: NỮ, NAM)
    const closeMegaMenuBtn = $('.btn-close-mega-menu'); // Nút đóng mega menu
    const navbarDropdownMenuLink = $('#navbarDropdownMenuLink'); // Link kích hoạt dropdown trên navbar
    const mainNavbar = $('#mainNavbar'); // Thanh điều hướng chính (Navbar)
    const mainMegaMenuContentWrapper = $('#main-mega-menu-content-wrapper'); // Vùng chứa nội dung chính của mega menu (hiển thị các mục lớn)
    const subCategoryDetailSection = $('#sub-category-detail-section'); // Vùng hiển thị chi tiết mục con (sản phẩm)
    const subCategoryItemsContainer = $('#sub-category-items-container'); // Container cho các mục con có hình ảnh
    const subCategoryBackText = $('#sub-category-back-text'); // Text cho nút quay lại
    const dynamicBannerArea = $('#dynamic-banner-area'); // Phần tử mới cho banner động
    // Các phần tử text và nút CTA trên banner (đã được định nghĩa trong _Layout.cshtml)
    const bannerTitle = $('#banner-title');
    const bannerSubtitle = $('#banner-subtitle');
    const bannerDescription = $('#banner-description');
    const bannerPrice = $('#banner-price');
    const bannerNewArrivalTag = $('#banner-new-arrival-tag');
    const bannerCtaButton = $('#banner-cta-button');
    const mainCarousel = $('#mainCarousel'); // Thêm biến cho carousel chính

    // THÊM CÁC PHẦN TỬ MỚI CHO CAROUSEL NAVIGATION VỚI ICON PHOSPHOR ICONS
    const carouselPrevBtn = $('<button class="carousel-control-custom carousel-control-prev-custom" type="button"><i class="ph ph-caret-left"></i></button>');
    const carouselNextBtn = $('<button class="carousel-control-custom carousel-control-next-custom" type="button"><i class="ph ph-caret-right"></i></button>');
    const carouselIndicators = $('<div class="carousel-indicators-custom"></div>');

    dynamicBannerArea.append(carouselPrevBtn, carouselNextBtn, carouselIndicators);

    // ẨN CÁC NÚT ĐIỀU HƯỚNG CAROUSEL NGAY TỪ ĐẦU
    carouselPrevBtn.hide();
    carouselNextBtn.hide();

    // KHAI BÁO BIẾN backButton - ĐÂY LÀ PHẦN ĐÃ ĐƯỢC THÊM VÀO
    const backButton = $('#backButton'); // Đảm bảo ID này khớp với nút Back trong HTML của bạn

    let activeCategory = null; // Biến để lưu trữ slug của danh mục đang hoạt động (ví dụ: 'nu', 'nam')
    let activeSubCategorySlug = null; // Biến để lưu trữ slug của mục con đang hoạt động trong phiên làm việc hiện tại của menu
    let currentMegaMenuData = null; // Biến để lưu trữ dữ liệu mega menu hiện tại từ API (sẽ là CategoryViewModel)
    // Đối tượng để lưu trữ slug của mục con cuối cùng được xem cho mỗi danh mục cha
    // Ví dụ: { 'nu': 'do-mac-ngoai', 'nam': 'quan-jean' }
    let lastActiveSubCategoryPerMainCategory = {};

    let closeMenuTimeout; // Biến để lưu trữ timeout cho việc đóng menu

    let currentBannerIndex = 0; // Index của banner hiện tại trong mainCarouselBanners
    let currentMainCarouselBanners = []; // Mảng chứa các banner của danh mục đang hoạt động

    // Biến để debounce sự kiện cuộn chuột
    let isScrolling = false;
    const SCROLL_DEBOUNCE_TIME = 500; // Thời gian debounce (ms)

    // Base URL cho API của bạn
    // QUAN TRỌNG: Thay thế 'https://localhost:44328' bằng URL và cổng thực tế của backend ASP.NET Core của bạn
    const API_BASE_URL = 'https://localhost:44328'; // Cập nhật cổng API

    // URL ảnh placeholder mặc định (Màu trắng tinh, không chữ)
    const DEFAULT_BANNER_PLACEHOLDER = 'https://placehold.co/1920x1080/FFFFFF/FFFFFF';

    // ĐỊNH NGHĨA THỨ TỰ CÁC DANH MỤC CHÍNH ĐỂ XÁC ĐỊNH HƯỚNG TRƯỢT BANNER
    const categoryOrder = ['nu', 'nam', 'tre-em', 'tre-so-sinh'];

    /**
     * @brief Xây dựng HTML cho phần nội dung chính của mega menu từ dữ liệu JSON.
     * @param {object} data - Đối tượng CategoryViewModel chứa dữ liệu danh mục và mục con.
     * @returns {string} HTML đã tạo.
     */
    function buildMegaMenuHtml(data) {
        // Tạo một đối tượng jQuery để chứa nội dung, an toàn hơn so với nối chuỗi
        let $megaMenuContent = $('<div class="mega-menu-category-content"></div>');

        currentMegaMenuData = data; // Lưu trữ dữ liệu vào biến toàn cục

        if (data && data.subCategories) {
            data.subCategories.forEach(subCategory => {
                const iconUrl = subCategory.iconUrl || `https://placehold.co/20x20/E0E0E0/333333?text=Icon`; // Fallback icon
                const $iconHtml = $(`<img src="${iconUrl}" alt="${subCategory.name}" class="category-item-icon">`);

                // Tạo thẻ <a> bằng jQuery để đảm bảo cú pháp và thoát ký tự đúng cách
                const $categoryItem = $('<a></a>')
                    .addClass('category-item clickable-sub-category sub-category-level-1')
                    .attr('data-parent-category-slug', activeCategory)
                    .attr('data-sub-category-id-level1', subCategory.id)
                    // THÊM LẠI thuộc tính data-sub-category-name-level1
                    .attr('data-sub-category-name-level1', subCategory.name) // Hoàn tác về trạng thái ban đầu
                    .attr('href', '#')
                    .append($iconHtml)
                    .append($('<p></p>').addClass('category-item-name').text(subCategory.name)); // Sử dụng .text() để gán nội dung an toàn

                $megaMenuContent.append($categoryItem);
            });
        }
        return $megaMenuContent.prop('outerHTML'); // Trả về chuỗi HTML đã tạo
    }

    /**
     * @brief Hiển thị chi tiết mục con (danh sách sản phẩm) dựa trên slug của mục con.
     * @param {string} subCategoryIdLevel1 - ID của mục con cấp 1.
     * @param {string} subCategoryNameLevel1 - Tên của mục con cấp 1.
     * @param {string} parentCategorySlug - Slug của danh mục cha (NỮ, NAM, ...).
     */
    function displaySubCategoryDetails(subCategoryIdLevel1, subCategoryNameLevel1, parentCategorySlug) {
        console.log("displaySubCategoryDetails called for ID:", subCategoryIdLevel1, "Name:", subCategoryNameLevel1); // Debug log
        subCategoryItemsContainer.empty(); // Rõ ràng làm trống container ngay từ đầu

        if (!currentMegaMenuData || !currentMegaMenuData.subCategories) {
            console.error("Không có dữ liệu mega menu để hiển thị chi tiết mục con.");
            subCategoryItemsContainer.html('<div class="text-center p-4 text-danger">Lỗi: Không có dữ liệu menu.</div>');
            return;
        }

        // Tìm mục con cấp 1 tương ứng
        const targetSubCategoryLevel1 = currentMegaMenuData.subCategories.find(subCat => subCat.id === parseInt(subCategoryIdLevel1));
        console.log("targetSubCategoryLevel1 object found:", targetSubCategoryLevel1); // Log đối tượng tìm được
        if (!targetSubCategoryLevel1) {
            console.error("Không tìm thấy mục con cấp 1 với ID:", subCategoryIdLevel1); // Log nếu không tìm thấy
            subCategoryItemsContainer.html('<div class="text-center p-4 text-muted">Không tìm thấy danh mục con này.</div>');
            return;
        }

        // Cập nhật biến trạng thái
        activeSubCategorySlug = subCategoryIdLevel1; // Lưu ID của mục con cấp 1 đang được xem
        lastActiveSubCategoryPerMainCategory[parentCategorySlug] = subCategoryIdLevel1;

        // Ẩn vùng nội dung chính và hiển thị vùng chi tiết mục con
        mainMegaMenuContentWrapper.removeClass('is-active');
        subCategoryDetailSection.addClass('is-active');
        mainMegaMenuDropdown.find('.dropdown-menu').addClass('sub-category-active');

        // An toàn khi gọi toUpperCase() bằng cách đảm bảo subCategoryNameLevel1 là chuỗi
        subCategoryBackText.text((subCategoryNameLevel1 || '').toUpperCase()); // Đảm bảo là chuỗi rỗng nếu undefined/null
        backButton.data('main-category', parentCategorySlug);

        // Tạo một đối tượng jQuery để chứa nội dung, an toàn hơn so với nối chuỗi
        let $contentContainer = $('<div></div>');

        // Kiểm tra xem có childCategories (mục con cấp 2) hay không
        if (targetSubCategoryLevel1.childCategories && targetSubCategoryLevel1.childCategories.length > 0) {
            console.log("childCategories to display:", targetSubCategoryLevel1.childCategories); // Debug log
            const numColumns = 4; // Số cột cố định cho các mục con cấp 2

            // Chia các mục con cấp 2 vào các cột
            const columnsData = Array.from({ length: numColumns }, () => []);
            const childCategories = targetSubCategoryLevel1.childCategories;

            for (let i = 0; i < childCategories.length; i++) {
                columnsData[i % numColumns].push(childCategories[i]);
            }

            // Tạo các cột và thêm mục con cấp 2 vào
            for (let i = 0; i < numColumns; i++) {
                let $column = $('<div class="sub-category-column"></div>');
                const columnChildCategories = columnsData[i];

                for (const childCat of columnChildCategories) {
                    const imageUrl = childCat.imageUrl || `https://placehold.co/80x80/E0E0E0/333333?text=Img`; // Ảnh cho mục con cấp 2
                    const $imageHtml = $(`<img src="${imageUrl}" alt="${childCat.name}">`);

                    // Tạo thẻ <a> bằng jQuery
                    const $subCategoryItemLink = $('<a></a>')
                        .addClass('dropdown-item text-dark sub-category-item-link sub-category-level-2')
                        .attr('data-sub-category-id', childCat.id) // ID của mục con cấp 2 để chuyển hướng
                        .attr('href', '#')
                        .append($imageHtml)
                        .append($('<p></p>').text(childCat.name)); // Sử dụng .text() để gán nội dung an toàn

                    $column.append($subCategoryItemLink);
                }
                $contentContainer.append($column);
            }
        }
        // Nếu không có mục con cấp 2, kiểm tra xem có sản phẩm trực tiếp không
        else if (targetSubCategoryLevel1.products && targetSubCategoryLevel1.products.length > 0) {
            console.log("Direct products to display:", targetSubCategoryLevel1.products); // Debug log
            let $row = $('<div class="row"></div>'); // Sử dụng grid Bootstrap cho sản phẩm
            targetSubCategoryLevel1.products.forEach(product => {
                const imageUrl = product.image || `https://placehold.co/80x80/E0E0E0/333333?text=Product`; // Ảnh sản phẩm
                const $productItemLink = $('<a></a>')
                    .addClass('product-item-link')
                    .attr('href', product.link || '#')
                    .append($('<img>').attr('src', imageUrl).attr('alt', product.name).addClass('img-fluid rounded'))
                    .append($('<p></p>').addClass('product-item-name').text(product.name)); // Sử dụng .text() để gán nội dung an toàn

                $row.append($('<div></div>').addClass('col-6 col-md-4 col-lg-3 mb-3').append($productItemLink));
            });
            $contentContainer.append($row);
        }
        // Nếu không có cả mục con cấp 2 và sản phẩm trực tiếp
        else {
            console.warn("Không tìm thấy dữ liệu mục con cấp 2 hoặc sản phẩm trực tiếp cho mục con cấp 1:", subCategoryNameLevel1);
            $contentContainer.html('<div class="text-center p-4 text-muted">Không có mục con hoặc sản phẩm trong danh mục này.</div>');
        }

        // Log the content of $contentContainer before appending
        console.log("Content to be appended to subCategoryItemsContainer:", $contentContainer.html());

        // Chèn toàn bộ nội dung đã tạo vào container
        subCategoryItemsContainer.append($contentContainer.children());

        // Gắn lại sự kiện click cho các mục con cấp 2 (nếu có)
        attachSubCategoryLevel2ClickEvent();
    }

    /**
     * @brief Cập nhật banner với hiệu ứng trượt.
     * @param {string} imageUrl - URL của ảnh banner mới.
     * @param {object} bannerData - Dữ liệu chi tiết của banner (title, subtitle, price, etc.).
     * @param {string} animationType - Loại animation ('horizontal' cho trái/phải, 'vertical' cho trên/dưới).
     * @param {string} direction - Hướng trượt ('left', 'right', 'up', 'down').
     */
    function updateBanner(imageUrl, bannerData, animationType, direction) {
        const currentCarouselItem = dynamicBannerArea.find('.carousel-item.active');

        // 1. Tạo carousel-item mới
        const newCarouselItem = $('<div class="carousel-item"></div>');
        newCarouselItem.css('background-image', `url('${imageUrl || DEFAULT_BANNER_PLACEHOLDER}')`);

        // 2. Tạo carousel-caption cho banner mới
        const newCarouselCaption = $(`
            <div class="carousel-caption">
                <span id="banner-new-arrival-tag" class="new-arrival-tag" style="display: none;">Hàng mới về</span>
                <h5 id="banner-title" style="display: none;"></h5>
                <p id="banner-subtitle" style="display: none;"></p>
                <p id="banner-description" style="display: none;"></p>
                <p id="banner-price" class="price-text" style="display: none;"></p>
                <a id="banner-cta-button" class="btn btn-primary" href="#" style="display: none;"></a>
            </div>
        `);
        newCarouselItem.append(newCarouselCaption);

        // Cập nhật nội dung text của banner mới
        if (bannerData && bannerData.title) {
            newCarouselCaption.addClass('show-content-bg');
            newCarouselCaption.find('#banner-title').text(bannerData.title || '').toggle(!!bannerData.title);
            newCarouselCaption.find('#banner-subtitle').text(bannerData.subtitle || '').toggle(!!bannerData.subtitle);
            newCarouselCaption.find('#banner-description').text(bannerData.description || '').toggle(!!bannerData.description);
            newCarouselCaption.find('#banner-price').text((bannerData.price !== null && bannerData.price !== undefined) ? `Giá: ${bannerData.price.toLocaleString('vi-VN')} VNĐ` : '').toggle(bannerData.price !== null && bannerData.price !== undefined);
            newCarouselCaption.find('#banner-new-arrival-tag').toggle(!!bannerData.isNewArrival);
            newCarouselCaption.find('#banner-cta-button').text(bannerData.callToActionText || '').attr('href', bannerData.callToActionUrl || '#').toggle(!!(bannerData.callToActionText && bannerData.callToActionUrl));
        } else {
            newCarouselCaption.removeClass('show-content-bg');
            newCarouselCaption.find('#banner-title').empty().hide();
            newCarouselCaption.find('#banner-subtitle').empty().hide();
            newCarouselCaption.find('#banner-description').empty().hide();
            newCarouselCaption.find('#banner-price').empty().hide();
            newCarouselCaption.find('#banner-new-arrival-tag').hide();
            newCarouselCaption.find('#banner-cta-button').empty().hide();
        }

        // 3. Xác định lớp CSS cho hiệu ứng trượt
        let newBannerStartClass = '';
        let currentBannerEndClass = '';

        if (animationType === 'horizontal') {
            if (direction === 'left') { // Next (trượt sang trái)
                newBannerStartClass = 'from-right';
                currentBannerEndClass = 'to-left';
            } else { // Prev (trượt sang phải)
                newBannerStartClass = 'from-left';
                currentBannerEndClass = 'to-right';
            }
        } else if (animationType === 'vertical') {
            if (direction === 'down') { // Cuộn xuống (chuyển banner tiếp theo)
                newBannerStartClass = 'from-bottom';
                currentBannerEndClass = 'to-top';
            } else { // Cuộn lên (chuyển banner trước đó)
                newBannerStartClass = 'from-top';
                currentBannerEndClass = 'to-bottom';
            }
        }

        // 4. Thêm banner mới vào DOM và áp dụng lớp khởi tạo
        dynamicBannerArea.append(newCarouselItem);
        newCarouselItem.addClass(newBannerStartClass);

        // Buộc trình duyệt reflow để đảm bảo lớp khởi tạo được áp dụng trước khi chuyển đổi
        void newCarouselItem[0].offsetWidth;

        // 5. Bắt đầu animation
        currentCarouselItem.addClass(currentBannerEndClass);
        currentCarouselItem.removeClass('active');

        newCarouselItem.removeClass(newBannerStartClass);
        newCarouselItem.addClass('active');

        // 6. Sau khi animation hoàn tất, loại bỏ banner cũ
        currentCarouselItem.one('transitionend', function () {
            $(this).remove();
        });
    }

    /**
     * @brief Cập nhật các chỉ số (dots) của carousel.
     * @param {number} totalBanners - Tổng số banner.
     * @param {number} activeIndex - Chỉ mục của banner đang hoạt động.
     */
    function updateCarouselIndicators(totalBanners, activeIndex) {
        carouselIndicators.empty();
        for (let i = 0; i < totalBanners; i++) {
            const indicatorBtn = $(`<button type="button" aria-label="Slide ${i + 1}"></button>`);
            if (i === activeIndex) {
                indicatorBtn.addClass('active').attr('aria-current', 'true');
            }
            carouselIndicators.append(indicatorBtn);
        }
    }

    /**
     * @brief Chuyển đổi banner carousel.
     * @param {string} direction - Hướng chuyển đổi ('prev' hoặc 'next').
     * @param {string} triggerType - Loại kích hoạt ('scroll' hoặc 'click').
     */
    function navigateCarousel(direction, triggerType = 'click') {
        if (currentMainCarouselBanners.length === 0) {
            console.warn("navigateCarousel: Không có banner nào để chuyển đổi.");
            return;
        }

        let newIndex = currentBannerIndex;
        if (direction === 'next') {
            newIndex = (currentBannerIndex + 1) % currentMainCarouselBanners.length;
        } else if (direction === 'prev') {
            newIndex = (currentBannerIndex - 1 + currentMainCarouselBanners.length) % currentMainCarouselBanners.length;
        }

        if (newIndex !== currentBannerIndex) {
            const nextBanner = currentMainCarouselBanners[newIndex];
            let slideDirection;
            let animationType;

            if (triggerType === 'scroll') {
                animationType = 'vertical';
                slideDirection = direction === 'next' ? 'down' : 'up';
            } else {
                animationType = 'horizontal';
                slideDirection = direction === 'next' ? 'left' : 'right';
            }

            updateBanner(nextBanner.imagePath, nextBanner, animationType, slideDirection);
            currentBannerIndex = newIndex;
            updateCarouselIndicators(currentMainCarouselBanners.length, currentBannerIndex);
        }
    }

    /**
     * @brief Tải nội dung danh mục chính từ API backend.
     * @param {string} categorySlug - Slug của danh mục chính cần tải.
     * @param {string} bannerAnimType - Loại animation cho banner ('horizontal' hoặc 'vertical').
     * @param {string} bannerDirection - Hướng animation cho banner ('left', 'right', 'up', 'down').
     */
    function loadMainCategoryContent(categorySlug, bannerAnimType = 'horizontal', bannerDirection = 'left') {
        const apiUrl = `${API_BASE_URL}/api/CategoryApi/GetMegaMenuData?categorySlug=${categorySlug}`;

        console.log("Đang gọi API tải danh mục chính:", apiUrl);

        $.ajax({
            url: apiUrl,
            method: 'GET',
            dataType: 'json',
            beforeSend: function () {
                dynamicCategoryContent.empty();
                dynamicCategoryContent.removeClass('content-transition-in');
                carouselPrevBtn.hide();
                carouselNextBtn.hide();
                carouselIndicators.empty();
            },
            success: function (data) {
                currentMegaMenuData = data;
                console.log("Dữ liệu danh mục chính nhận được:", data); // Log toàn bộ dữ liệu nhận được

                if (data) {
                    currentMainCarouselBanners = data.mainCarouselBanners || [];
                    currentBannerIndex = 0;

                    dynamicBannerArea.find('.carousel-item').remove();

                    if (currentMainCarouselBanners.length > 0) {
                        const firstBanner = currentMainCarouselBanners[0];
                        const initialBannerItem = $('<div class="carousel-item active"></div>');
                        initialBannerItem.css('background-image', `url('${firstBanner.imagePath || DEFAULT_BANNER_PLACEHOLDER}')`);

                        const initialCarouselCaption = $(`
                            <div class="carousel-caption">
                                <span id="banner-new-arrival-tag" class="new-arrival-tag" style="display: none;">Hàng mới về</span>
                                <h5 id="banner-title" style="display: none;"></h5>
                                <p id="banner-subtitle" style="display: none;"></p>
                                <p id="banner-description" style="display: none;"></p>
                                <p id="banner-price" class="price-text" style="display: none;"></p>
                                <a id="banner-cta-button" class="btn btn-primary" href="#" style="display: none;"></a>
                            </div>
                        `);
                        initialBannerItem.append(initialCarouselCaption);

                        if (firstBanner && firstBanner.title) {
                            initialCarouselCaption.addClass('show-content-bg');
                            initialCarouselCaption.find('#banner-title').text(firstBanner.title || '').toggle(!!firstBanner.title);
                            initialCarouselCaption.find('#banner-subtitle').text(firstBanner.subtitle || '').toggle(!!firstBanner.subtitle);
                            initialCarouselCaption.find('#banner-description').text(firstBanner.description || '').toggle(!!firstBanner.description);
                            initialCarouselCaption.find('#banner-price').text((firstBanner.price !== null && firstBanner.price !== undefined) ? `Giá: ${firstBanner.price.toLocaleString('vi-VN')} VNĐ` : '').toggle(firstBanner.price !== null && firstBanner.price !== undefined);
                            initialCarouselCaption.find('#banner-new-arrival-tag').toggle(!!firstBanner.isNewArrival);
                            initialCarouselCaption.find('#banner-cta-button').text(firstBanner.callToActionText || '').attr('href', firstBanner.callToActionUrl || '#').toggle(!!(firstBanner.callToActionText && firstBanner.callToActionUrl));
                        } else {
                            initialCarouselCaption.removeClass('show-content-bg');
                            initialCarouselCaption.find('#banner-title').empty().hide();
                            initialCarouselCaption.find('#banner-subtitle').empty().hide();
                            initialCarouselCaption.find('#banner-description').empty().hide();
                            initialCarouselCaption.find('#banner-price').empty().hide();
                            initialCarouselCaption.find('#banner-new-arrival-tag').hide();
                            initialCarouselCaption.find('#banner-cta-button').empty().hide();
                        }
                        dynamicBannerArea.append(initialBannerItem);
                        updateCarouselIndicators(currentMainCarouselBanners.length, currentBannerIndex);
                    } else {
                        const placeholderBannerItem = $('<div class="carousel-item active"></div>');
                        placeholderBannerItem.css('background-image', `url('${DEFAULT_BANNER_PLACEHOLDER}')`);
                        dynamicBannerArea.append(placeholderBannerItem);
                        carouselPrevBtn.hide();
                        carouselNextBtn.hide();
                    }


                    if (data.subCategories && data.subCategories.length > 0) {
                        const generatedHtml = buildMegaMenuHtml(data);
                        dynamicCategoryContent.html(generatedHtml);
                        dynamicCategoryContent.addClass('content-transition-in');

                        const previouslyActiveSubCategorySlug = lastActiveSubCategoryPerMainCategory[categorySlug];
                        if (previouslyActiveSubCategorySlug) {
                            const targetSubCategory = data.subCategories.find(subCat => subCat.id === parseInt(previouslyActiveSubCategorySlug)); // Tìm theo ID
                            if (targetSubCategory) {
                                displaySubCategoryDetails(previouslyActiveSubCategorySlug, targetSubCategory.name, categorySlug);
                            } else {
                                mainMegaMenuContentWrapper.addClass('is-active');
                                subCategoryDetailSection.removeClass('is-active');
                                mainMegaMenuDropdown.find('.dropdown-menu').removeClass('sub-category-active');
                                activeSubCategorySlug = null;
                            }
                        } else {
                            mainMegaMenuContentWrapper.addClass('is-active');
                            subCategoryDetailSection.removeClass('is-active');
                            mainMegaMenuDropdown.find('.dropdown-menu').removeClass('sub-category-active');
                            activeSubCategorySlug = null;
                        }
                    } else {
                        dynamicCategoryContent.html('<div class="text-center p-4 text-muted">Không có dữ liệu cho danh mục này.</div>');
                        dynamicCategoryContent.removeClass('content-transition-in');
                        mainMegaMenuContentWrapper.addClass('is-active');
                        subCategoryDetailSection.removeClass('is-active');
                        mainMegaMenuDropdown.find('.dropdown-menu').removeClass('sub-category-active');
                        activeSubCategorySlug = null;
                        carouselPrevBtn.hide();
                        carouselNextBtn.hide();
                        carouselIndicators.empty();
                    }
                } else {
                    dynamicCategoryContent.html('<div class="text-center p-4 text-muted">Không có dữ liệu cho danh mục này.</div>');
                    dynamicCategoryContent.removeClass('content-transition-in');
                    mainMegaMenuContentWrapper.addClass('is-active');
                    subCategoryDetailSection.removeClass('is-active');
                    mainMegaMenuDropdown.find('.dropdown-menu').removeClass('sub-category-active');
                    activeSubCategorySlug = null;
                    carouselPrevBtn.hide();
                    carouselNextBtn.hide();
                    carouselIndicators.empty();
                }
            },
            error: function (xhr, status, error) {
                console.error("Lỗi khi tải nội dung danh mục chính:", status, error);
                console.error("XHR status:", xhr.status);
                console.error("XHR responseText:", xhr.responseText);
                dynamicCategoryContent.html('<div class="text-center p-4 text-danger">Không thể tải nội dung danh mục. Vui lòng thử lại sau.</div>');
                dynamicCategoryContent.removeClass('content-transition-in');
                mainMegaMenuContentWrapper.addClass('is-active');
                subCategoryDetailSection.removeClass('is-active');
                mainMegaMenuDropdown.find('.dropdown-menu').removeClass('sub-category-active');
                activeSubCategorySlug = null;
                carouselPrevBtn.hide();
                carouselNextBtn.hide();
                carouselIndicators.empty();
            }
        });
    }

    // --- LOGIC MỚI: GẮN SỰ KIỆN CLICK CHO CÁC MỤC CON CẤP 1 ---
    // Khi click vào mục con cấp 1, hiển thị chi tiết mục con cấp 2
    $(document).on('click', '.sub-category-level-1', function (e) {
        e.preventDefault();
        const parentCategorySlug = $(this).data('parent-category-slug');
        const subCategoryIdLevel1 = $(this).data('sub-category-id-level1');
        const subCategoryNameLevel1 = $(this).data('sub-category-name-level1'); // Lấy tên từ data attribute

        displaySubCategoryDetails(subCategoryIdLevel1, subCategoryNameLevel1, parentCategorySlug);
    });

    // --- LOGIC MỚI: GẮN SỰ KIỆN CLICK CHO CÁC MỤC CON CẤP 2 ---
    // Khi click vào mục con cấp 2, chuyển hướng đến trang ProductList.cshtml
    function attachSubCategoryLevel2ClickEvent() {
        subCategoryItemsContainer.off('click', '.sub-category-level-2'); // Gỡ bỏ sự kiện cũ để tránh trùng lặp
        subCategoryItemsContainer.on('click', '.sub-category-level-2', function (e) {
            e.preventDefault();
            const subCategoryId = $(this).data('sub-category-id'); // Lấy ID của mục con cấp 2

            if (subCategoryId) {
                window.location.href = `/Product/ProductList?categoryId=${subCategoryId}`;
            }
        });
        // Thêm sự kiện click cho các sản phẩm trực tiếp
        subCategoryItemsContainer.off('click', '.product-item-link');
        subCategoryItemsContainer.on('click', '.product-item-link', function (e) {
            e.preventDefault();
            const productLink = $(this).attr('href');
            if (productLink && productLink !== '#') {
                window.location.href = productLink;
            }
        });
    }

    /**
     * @brief Đóng Mega Menu.
     */
    function closeMegaMenu() {
        mainMegaMenuDropdown.removeClass('show');
        navbarDropdownMenuLink.attr('aria-expanded', 'false');
        mainMegaMenuDropdown.find('.dropdown-menu').removeClass('show');
        mainNavbar.removeClass('menu-active');
        closeMegaMenuBtn.hide();
        dynamicCategoryContent.removeClass('content-transition-in');
        carouselPrevBtn.hide();
        carouselNextBtn.hide();
        carouselIndicators.empty();

        subCategoryDetailSection.removeClass('is-active');
        mainMegaMenuContentWrapper.addClass('is-active');
        mainMegaMenuDropdown.find('.dropdown-menu').removeClass('sub-category-active');
    }

    // Biến cờ để theo dõi xem chuột có đang ở trong khu vực menu hay không
    let isMouseInMenuArea = false;

    // Gắn sự kiện mouseenter cho toàn bộ khu vực menu (navbar và dropdown)
    mainNavbar.on('mouseenter', function () {
        isMouseInMenuArea = true;
        cancelCloseMenuTimer();
    });

    mainMegaMenuDropdown.on('mouseenter', function () {
        isMouseInMenuArea = true;
        cancelCloseMenuTimer();
    });

    categoryTabs.on('mouseenter', function () {
        isMouseInMenuArea = true;
        cancelCloseMenuTimer();

        const targetCategory = $(this).data('category-target');
        const bannerUrlFromTab = $(this).data('banner-url');

        let slideDirection = 'left';
        let animationType = 'horizontal';

        if (activeCategory && targetCategory) {
            const currentIndex = categoryOrder.indexOf(activeCategory);
            const targetIndex = categoryOrder.indexOf(targetCategory);

            if (targetIndex > currentIndex) {
                slideDirection = 'left';
            } else if (targetIndex < currentIndex) {
                slideDirection = 'right';
            }
        }

        if (activeCategory !== targetCategory) {
            categoryTabs.removeClass('active-tab');
            $(this).addClass('active-tab');

            activeCategory = targetCategory;
            activeSubCategorySlug = null;
            loadMainCategoryContent(activeCategory, animationType, slideDirection);

        } else {
            if (activeSubCategorySlug) {
                // Nếu đã có mục con cấp 1 đang active, hiển thị lại chi tiết của nó
                // Cần tìm lại tên của subCategoryLevel1 từ currentMegaMenuData
                const currentSubCategory = currentMegaMenuData.subCategories.find(subCat => subCat.id === parseInt(activeSubCategorySlug));
                if (currentSubCategory) {
                    displaySubCategoryDetails(activeSubCategorySlug, currentSubCategory.name, activeCategory);
                } else {
                    // Fallback nếu không tìm thấy subCategory
                    mainMegaMenuContentWrapper.addClass('is-active');
                    subCategoryDetailSection.removeClass('is-active');
                    mainMegaMenuDropdown.find('.dropdown-menu').removeClass('sub-category-active');
                    activeSubCategorySlug = null;
                }
            } else {
                // Nếu không có mục con cấp 1 nào active, hiển thị lại nội dung chính
                mainMegaMenuContentWrapper.addClass('is-active');
                subCategoryDetailSection.removeClass('is-active');
                mainMegaMenuDropdown.find('.dropdown-menu').removeClass('sub-category-active');
                activeSubCategorySlug = null;
            }
        }

        mainMegaMenuDropdown.addClass('show');
        navbarDropdownMenuLink.attr('aria-expanded', 'true');
        mainMegaMenuDropdown.find('.dropdown-menu').addClass('show');
        mainNavbar.addClass('menu-active');
        closeMegaMenuBtn.show();
    });

    // Gắn sự kiện mouseleave cho toàn bộ khu vực menu (navbar và dropdown)
    mainNavbar.on('mouseleave', function (e) {
        if (!$(e.relatedTarget).closest('#mainMegaMenuDropdown').length && !$(e.relatedTarget).closest('.category-tab').length) {
            isMouseInMenuArea = false;
            startCloseMenuTimer();
        }
    });

    mainMegaMenuDropdown.on('mouseleave', function (e) {
        if (!$(e.relatedTarget).closest('#mainNavbar').length && !$(e.relatedTarget).closest('.category-tab').length) {
            isMouseInMenuArea = false;
            startCloseMenuTimer();
        }
    });

    // Hàm để bắt đầu hẹn giờ đóng menu
    function startCloseMenuTimer() {
        clearTimeout(closeMenuTimeout);
        closeMenuTimeout = setTimeout(function () {
            if (!isMouseInMenuArea) {
                closeMegaMenu();
            }
        }, 300);
    }

    // Hàm để hủy hẹn giờ đóng menu
    function cancelCloseMenuTimer() {
        clearTimeout(closeMenuTimeout);
    }

    // Xử lý nút đóng mega menu
    closeMegaMenuBtn.on('click', function () {
        closeMegaMenu();
    });

    // Xử lý khi nhấp vào bất kỳ đâu bên ngoài dropdown để đóng nó
    $(document).on('click', function (e) {
        if (!mainMegaMenuDropdown.is(e.target) && mainMegaMenuDropdown.has(e.target).length === 0 &&
            !categoryTabs.is(e.target) && categoryTabs.has(e.target).length === 0 &&
            !closeMegaMenuBtn.is(e.target) && closeMegaMenuBtn.has(e.target).length === 0) {
            closeMegaMenu();
        }
    });

    // Xử lý sự kiện click cho nút quay lại trong chi tiết mục con
    backButton.on('click', function (e) {
        e.preventDefault();
        const mainCategory = $(this).data('main-category');

        subCategoryDetailSection.removeClass('is-active');
        mainMegaMenuContentWrapper.addClass('is-active');
        mainMegaMenuDropdown.find('.dropdown-menu').removeClass('sub-category-active');

        dynamicCategoryContent.removeClass('content-transition-in');
        void dynamicCategoryContent[0].offsetWidth;
        dynamicCategoryContent.addClass('content-transition-in');

        if (mainCategory) {
            if (currentMegaMenuData && currentMegaMenuData.subCategories) {
                const generatedHtml = buildMegaMenuHtml(currentMegaMenuData);
                dynamicCategoryContent.html(generatedHtml);
                dynamicCategoryContent.addClass('content-transition-in');

                categoryTabs.removeClass('active-tab');
                $(`[data-category-target="${mainCategory}"]`).addClass('active-tab');
                activeCategory = mainCategory;
                activeSubCategorySlug = null;
                lastActiveSubCategoryPerMainCategory[mainCategory] = null;

                const firstBanner = currentMegaMenuData && currentMegaMenuData.mainCarouselBanners && currentMegaMenuData.mainCarouselBanners.length > 0 ? currentMegaMenuData.mainCarouselBanners[0] : null;

                dynamicBannerArea.find('.carousel-item').remove();

                const initialBannerItem = $('<div class="carousel-item active"></div>');
                initialBannerItem.css('background-image', `url('${firstBanner ? firstBanner.imagePath : DEFAULT_BANNER_PLACEHOLDER}')`);

                const initialCarouselCaption = $(`
                    <div class="carousel-caption">
                        <span id="banner-new-arrival-tag" class="new-arrival-tag" style="display: none;">Hàng mới về</span>
                        <h5 id="banner-title" style="display: none;"></h5>
                        <p id="banner-subtitle" style="display: none;"></p>
                        <p id="banner-description" style="display: none;"></p>
                        <p id="banner-price" class="price-text" style="display: none;"></p>
                        <a id="banner-cta-button" class="btn btn-primary" href="#" style="display: none;"></a>
                    </div>
                `);
                initialBannerItem.append(initialCarouselCaption);

                if (firstBanner && firstBanner.title) {
                    initialCarouselCaption.addClass('show-content-bg');
                    initialCarouselCaption.find('#banner-title').text(firstBanner.title || '').toggle(!!firstBanner.title);
                    initialCarouselCaption.find('#banner-subtitle').text(firstBanner.subtitle || '').toggle(!!firstBanner.subtitle);
                    initialCarouselCaption.find('#banner-description').text(firstBanner.description || '').toggle(!!firstBanner.description);
                    initialCarouselCaption.find('#banner-price').text((firstBanner.price !== null && firstBanner.price !== undefined) ? `Giá: ${firstBanner.price.toLocaleString('vi-VN')} VNĐ` : '').toggle(firstBanner.price !== null && firstBanner.price !== undefined);
                    initialCarouselCaption.find('#banner-new-arrival-tag').toggle(!!firstBanner.isNewArrival);
                    initialCarouselCaption.find('#banner-cta-button').text(firstBanner.callToActionText || '').attr('href', firstBanner.callToActionUrl || '#').toggle(!!(firstBanner.callToActionText && firstBanner.callToActionUrl));
                } else {
                    initialCarouselCaption.removeClass('show-content-bg');
                    initialCarouselCaption.find('#banner-title').empty().hide();
                    initialCarouselCaption.find('#banner-subtitle').empty().hide();
                    initialCarouselCaption.find('#banner-description').empty().hide();
                    initialCarouselCaption.find('#banner-price').empty().hide();
                    initialCarouselCaption.find('#banner-new-arrival-tag').hide();
                    initialCarouselCaption.find('#banner-cta-button').empty().hide();
                }
                dynamicBannerArea.append(initialBannerItem);
                updateCarouselIndicators(currentMainCarouselBanners.length, currentBannerIndex);

                carouselPrevBtn.hide();
                carouselNextBtn.hide();
                carouselIndicators.empty();

            } else {
                closeMegaMenu();
            }

        } else {
            closeMegaMenu();
        }
    });

    // Xử lý khi nhấp vào bất kỳ đâu bên ngoài dropdown để đóng nó
    $(document).on('click', function (e) {
        // Kiểm tra xem click có nằm ngoài mainMegaMenuDropdown, categoryTabs và closeMegaMenuBtn không
        const isClickInsideMegaMenu = mainMegaMenuDropdown.is(e.target) || mainMegaMenuDropdown.has(e.target).length > 0;
        const isClickOnCategoryTab = categoryTabs.is(e.target) || categoryTabs.has(e.target).length > 0;
        const isClickOnCloseBtn = closeMegaMenuBtn.is(e.target) || closeMegaMenuBtn.has(e.target).length > 0;

        if (!isClickInsideMegaMenu && !isClickOnCategoryTab && !isClickOnCloseBtn) {
            closeMegaMenu();
        }
    });


    const bottomNavIcons = $('.bottom-nav-icons .nav-icon-circle');

    // Định nghĩa một hàm placeholder cho chức năng tìm kiếm
    function openSearchModal() {
        // Logic để hiển thị modal tìm kiếm sẽ được thêm vào đây
        console.log("Mở modal tìm kiếm...");
        // Ví dụ: $('#searchModal').modal('show');
    }

    bottomNavIcons.on('click', function (e) {
        // Lấy href của liên kết được click
        const href = $(this).attr('href');

        // Cập nhật lớp 'active' cho icon được chọn
        // Đầu tiên, xóa lớp 'active' khỏi tất cả các icon
        bottomNavIcons.removeClass('active');
        // Sau đó, thêm lớp 'active' vào icon vừa được click
        $(this).addClass('active');

        // Xử lý logic cụ thể cho từng nút
        // Nút Trang chủ (Home)
        if (href === '#') {
            e.preventDefault(); // Ngăn chặn hành vi mặc định của thẻ <a>
            console.log("Điều hướng đến trang chủ, mục 'Nữ'.");
            // Chuyển hướng đến trang chủ với tham số để tải danh mục 'nu'
            window.location.href = '/?category=nu';
        }
        // Nút Tìm kiếm (Search)
        else if (href === '/Search') {
            e.preventDefault(); // Ngăn chặn hành vi mặc định
            console.log("Nút tìm kiếm được nhấn.");
            // Gọi hàm để mở modal tìm kiếm
            openSearchModal();
        }
        // Nút Người dùng (User) - sẽ tự động chuyển hướng vì không có e.preventDefault()
        // Nó đã được định nghĩa trong HTML: <a href="/Account/Login" ...>
        else {
            // Mọi liên kết khác sẽ được xử lý mặc định bởi trình duyệt
            console.log("Điều hướng đến trang:", href);
        }
    });

    // Tải nội dung danh mục "NỮ" mặc định khi trang tải lần đầu
    activeCategory = 'nu';
    $(`[data-category-target="${activeCategory}"]`).addClass('active-tab');
    loadMainCategoryContent(activeCategory, 'horizontal', 'left');

    // Gắn sự kiện click cho nút điều hướng carousel
    carouselPrevBtn.on('click', function () {
        navigateCarousel('prev', 'click');
    });

    carouselNextBtn.on('click', function () {
        navigateCarousel('next', 'click');
    });

    // Gắn sự kiện click cho các chỉ số carousel (dots)
    carouselIndicators.on('click', 'button', function () {
        const slideTo = $(this).index();
        if (slideTo !== currentBannerIndex) {
            const newIndex = slideTo;
            const nextBanner = currentMainCarouselBanners[newIndex];
            const slideDirection = (newIndex > currentBannerIndex) ? 'left' : 'right';
            updateBanner(nextBanner.imagePath, nextBanner, 'horizontal', slideDirection);
            currentBannerIndex = newIndex;
            updateCarouselIndicators(currentMainCarouselBanners.length, currentBannerIndex);
        }
    });

    // Gắn sự kiện cuộn chuột (wheel) cho khu vực banner
    dynamicBannerArea.on('wheel', function (e) {
        e.preventDefault();

        if (isScrolling) {
            return;
        }

        isScrolling = true;
        const delta = e.originalEvent.deltaY;

        if (delta > 0) {
            navigateCarousel('next', 'scroll');
        } else if (delta < 0) {
            navigateCarousel('prev', 'scroll');
        }

        setTimeout(() => {
            isScrolling = false;
        }, SCROLL_DEBOUNCE_TIME);
    });
});
