// config.js - Cấu hình chung cho ứng dụng

export const CONFIG = {
    // Base URL cho API
    API_BASE_URL: 'https://localhost:44328',

    // URL ảnh placeholder mặc định
    DEFAULT_BANNER_PLACEHOLDER: 'https://placehold.co/1920x1080/FFFFFF/FFFFFF',

    // Thời gian debounce cho sự kiện cuộn chuột (ms)
    SCROLL_DEBOUNCE_TIME: 500,

    // Thời gian delay để đóng menu (ms)
    MENU_CLOSE_DELAY: 300,

    // Số cột hiển thị cho mục con cấp 2
    SUB_CATEGORY_COLUMNS: 4,

    // Thứ tự các danh mục chính
    CATEGORY_ORDER: ['nu', 'nam', 'tre-em', 'tre-so-sinh'],

    // Danh mục mặc định khi tải trang
    DEFAULT_CATEGORY: 'nu'
};