// menu-builder.js - Xây dựng HTML cho mega menu

import { CONFIG } from './config.js';

export class MenuBuilder {
    /**
     * Xây dựng HTML cho phần nội dung chính của mega menu
     */
    static buildMegaMenuHtml(data, activeCategory) {
        let $megaMenuContent = $('<div class="mega-menu-category-content"></div>');

        if (data && data.subCategories) {
            data.subCategories.forEach(subCategory => {
                const iconUrl = subCategory.iconUrl || 'https://placehold.co/20x20/E0E0E0/333333?text=Icon';
                const $iconHtml = $(`<img src="${iconUrl}" alt="${subCategory.name}" class="category-item-icon">`);

                const $categoryItem = $('<a></a>')
                    .addClass('category-item clickable-sub-category sub-category-level-1')
                    .attr('data-parent-category-slug', activeCategory)
                    .attr('data-sub-category-id-level1', subCategory.id)
                    .attr('data-sub-category-name-level1', subCategory.name)
                    .attr('href', '#')
                    .append($iconHtml)
                    .append($('<p></p>').addClass('category-item-name').text(subCategory.name));

                $megaMenuContent.append($categoryItem);
            });
        }

        return $megaMenuContent.prop('outerHTML');
    }

    /**
     * Xây dựng nội dung chi tiết cho mục con cấp 2
     */
    static buildSubCategoryContent(targetSubCategoryLevel1) {
        let $contentContainer = $('<div></div>');

        // Kiểm tra xem có childCategories (mục con cấp 2) hay không
        if (targetSubCategoryLevel1.childCategories && targetSubCategoryLevel1.childCategories.length > 0) {
            console.log("childCategories to display:", targetSubCategoryLevel1.childCategories);

            const numColumns = CONFIG.SUB_CATEGORY_COLUMNS;
            const columnsData = Array.from({ length: numColumns }, () => []);
            const childCategories = targetSubCategoryLevel1.childCategories;

            // Chia các mục con cấp 2 vào các cột
            for (let i = 0; i < childCategories.length; i++) {
                columnsData[i % numColumns].push(childCategories[i]);
            }

            // Tạo các cột và thêm mục con cấp 2 vào
            for (let i = 0; i < numColumns; i++) {
                let $column = $('<div class="sub-category-column"></div>');
                const columnChildCategories = columnsData[i];

                for (const childCat of columnChildCategories) {
                    const imageUrl = childCat.imageUrl || 'https://placehold.co/80x80/E0E0E0/333333?text=Img';
                    const $imageHtml = $(`<img src="${imageUrl}" alt="${childCat.name}">`);

                    const $subCategoryItemLink = $('<a></a>')
                        .addClass('dropdown-item text-dark sub-category-item-link sub-category-level-2')
                        .attr('data-sub-category-id', childCat.id)
                        .attr('href', '#')
                        .append($imageHtml)
                        .append($('<p></p>').text(childCat.name));

                    $column.append($subCategoryItemLink);
                }
                $contentContainer.append($column);
            }
        }
        // Nếu không có mục con cấp 2, kiểm tra xem có sản phẩm trực tiếp không
        else if (targetSubCategoryLevel1.products && targetSubCategoryLevel1.products.length > 0) {
            console.log("Direct products to display:", targetSubCategoryLevel1.products);

            let $row = $('<div class="row"></div>');
            targetSubCategoryLevel1.products.forEach(product => {
                const imageUrl = product.image || 'https://placehold.co/80x80/E0E0E0/333333?text=Product';

                const $productItemLink = $('<a></a>')
                    .addClass('product-item-link')
                    .attr('href', product.link || '#')
                    .append($('<img>').attr('src', imageUrl).attr('alt', product.name).addClass('img-fluid rounded'))
                    .append($('<p></p>').addClass('product-item-name').text(product.name));

                $row.append($('<div></div>').addClass('col-6 col-md-4 col-lg-3 mb-3').append($productItemLink));
            });
            $contentContainer.append($row);
        }
        // Nếu không có cả mục con cấp 2 và sản phẩm trực tiếp
        else {
            console.warn("Không tìm thấy dữ liệu mục con cấp 2 hoặc sản phẩm trực tiếp");
            $contentContainer.html('<div class="text-center p-4 text-muted">Không có mục con hoặc sản phẩm trong danh mục này.</div>');
        }

        return $contentContainer;
    }
}