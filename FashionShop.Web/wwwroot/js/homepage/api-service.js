// api-service.js - Xử lý các API calls

import { CONFIG } from './config.js';

export class APIService {
    /**
     * Lấy dữ liệu mega menu từ API
     * @param {string} categorySlug - Slug của danh mục
     * @returns {Promise} Promise chứa dữ liệu hoặc lỗi
     */
    static async getMegaMenuData(categorySlug) {
        const apiUrl = `${CONFIG.API_BASE_URL}/api/CategoryApi/GetMegaMenuData?categorySlug=${categorySlug}`;

        console.log("Đang gọi API tải danh mục chính:", apiUrl);

        return new Promise((resolve, reject) => {
            $.ajax({
                url: apiUrl,
                method: 'GET',
                dataType: 'json',
                success: function (data) {
                    console.log("Dữ liệu danh mục chính nhận được:", data);
                    resolve(data);
                },
                error: function (xhr, status, error) {
                    console.error("Lỗi khi tải nội dung danh mục chính:", status, error);
                    console.error("XHR status:", xhr.status);
                    console.error("XHR responseText:", xhr.responseText);
                    reject({ xhr, status, error });
                }
            });
        });
    }

    /**
     * Lấy thông tin chi tiết sản phẩm (nếu cần trong tương lai)
     * @param {number} productId - ID của sản phẩm
     * @returns {Promise}
     */
    static async getProductDetails(productId) {
        const apiUrl = `${CONFIG.API_BASE_URL}/api/ProductApi/GetProductDetails?productId=${productId}`;

        return new Promise((resolve, reject) => {
            $.ajax({
                url: apiUrl,
                method: 'GET',
                dataType: 'json',
                success: resolve,
                error: reject
            });
        });
    }

    /**
     * Tìm kiếm sản phẩm (nếu cần trong tương lai)
     * @param {string} searchQuery - Từ khóa tìm kiếm
     * @returns {Promise}
     */
    static async searchProducts(searchQuery) {
        const apiUrl = `${CONFIG.API_BASE_URL}/api/ProductApi/Search?query=${encodeURIComponent(searchQuery)}`;

        return new Promise((resolve, reject) => {
            $.ajax({
                url: apiUrl,
                method: 'GET',
                dataType: 'json',
                success: resolve,
                error: reject
            });
        });
    }
}