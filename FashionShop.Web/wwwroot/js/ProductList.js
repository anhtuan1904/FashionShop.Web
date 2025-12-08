// JavaScript cho các chức năng tương tác trên trang danh sách sản phẩm
$(document).ready(function () {
    // Selectors for key elements on the page
    const productListContainer = $('#productListContainer');
    const loadingMessage = $('#loadingMessage');
    const errorMessage = $('#errorMessage');
    const noProductsFoundMessage = $('#noProductsFound');
    const productCountMessage = $('#productCountMessage');
    const currentCategoryTitle = $('#currentCategoryTitle');
    const subNavLinks = $('.new-sub-nav .nav-link');

    // A dummy data source to simulate fetching from an API
    const dummyProducts = [
        { id: 1, name: 'Áo Khoác Chống Tia UV Bỏ Túi Hoa Tiết', price: 784000, imageUrl: 'https://placehold.co/600x600/e0e0e0/ffffff?text=Product', colors: ['#000000', '#FFFFFF', '#ff99cc'] },
        { id: 2, name: 'Áo Khoác Chống Tia UV Bỏ Túi', price: 784000, imageUrl: 'https://placehold.co/600x600/f0e0e0/333333?text=Product', colors: ['#000000', '#FFFFFF', '#66b3ff'] },
        { id: 3, name: 'Áo Khoác Parka Hai Mặt', price: 784000, imageUrl: 'https://placehold.co/600x600/e0f0e0/333333?text=Product', colors: ['#000000', '#FFFFFF', '#ffcc99'] },
        { id: 4, name: 'Áo Blouson Vải Cotton', price: 980000, imageUrl: 'https://placehold.co/600x600/e0e0f0/333333?text=Product', colors: ['#000000', '#FFFFFF', '#ccccff'] },
        { id: 5, name: 'Áo Khoác Nỉ Lông Cừu', price: 680000, imageUrl: 'https://placehold.co/600x600/e0f0f0/333333?text=Product', colors: ['#000000', '#FFFFFF', '#99ff99'] },
        // Add more dummy products here
    ];

    /**
     * @brief Renders the product cards based on the provided product list.
     * @param {Array} products An array of product objects.
     */
    function renderProducts(products) {
        // Clear any existing products
        productListContainer.empty();

        // Show the product count
        productCountMessage.text(`${products.length} sản phẩm`);

        if (products.length === 0) {
            noProductsFoundMessage.show();
            return;
        }

        // Loop through the products and create the HTML for each card
        products.forEach(product => {
            let colorSwatches = product.colors.map(color => `<div class="color-swatch" style="background-color: ${color};"></div>`).join('');

            const productHtml = `
                <div class="product-card">
                    <img src="${product.imageUrl}" class="card-img-top" alt="${product.name}">
                    <div class="card-body">
                        <div class="product-card-colors">${colorSwatches}</div>
                        <h5 class="card-title">${product.name}</h5>
                        <p class="card-text">${product.price.toLocaleString('vi-VN')} VND</p>
                    </div>
                </div>
            `;
            productListContainer.append(productHtml);
        });
    }

    /**
     * @brief Fetches and displays products for a given category.
     * This function simulates an API call.
     * @param {string} categoryName The name of the category to fetch products for.
     */
    async function fetchProducts(categoryName) {
        loadingMessage.show();
        errorMessage.hide();
        noProductsFoundMessage.hide();
        productListContainer.empty();

        // Simulate an API call delay
        await new Promise(resolve => setTimeout(resolve, 500));

        try {
            // In a real application, you would make an AJAX call here
            // e.g., const response = await fetch(`/api/products?category=${categoryName}`);
            // const products = await response.json();

            // For this example, we'll just use the dummy data
            const products = dummyProducts.filter(p => p.name.includes(categoryName) || categoryName === 'All');

            // Update the main title based on the category
            currentCategoryTitle.text(categoryName.toUpperCase());

            renderProducts(products);
        } catch (error) {
            console.error('Failed to fetch products:', error);
            errorMessage.show();
        } finally {
            loadingMessage.hide();
        }
    }

    // Event listener for the sub-navigation links
    subNavLinks.on('click', function (e) {
        e.preventDefault();

        // Remove 'active' class from all links
        subNavLinks.removeClass('active');
        // Add 'active' class to the clicked link
        $(this).addClass('active');

        // Get the category name from the link's text and fetch products
        const categoryName = $(this).text();
        fetchProducts(categoryName);
    });

    // Initial load: fetch products for the default active category (or all)
    // We assume the first link is the default active one
    fetchProducts(subNavLinks.first().text() || 'All');

    // Add logic for filter and sort buttons here if needed
    // Example:
    // $('.filter-item .dropdown-menu').on('click', 'a', function() {
    //    // Implement filtering logic here
    // });
});
