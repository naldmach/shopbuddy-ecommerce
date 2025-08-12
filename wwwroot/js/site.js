// ShopBuddy E-commerce JavaScript functionality

document.addEventListener("DOMContentLoaded", function () {
  // Initialize tooltips
  var tooltipTriggerList = [].slice.call(
    document.querySelectorAll('[data-bs-toggle="tooltip"]')
  );
  var tooltipList = tooltipTriggerList.map(function (tooltipTriggerEl) {
    return new bootstrap.Tooltip(tooltipTriggerEl);
  });

  // Cart quantity validation
  const quantityInputs = document.querySelectorAll('input[name="quantity"]');
  quantityInputs.forEach((input) => {
    input.addEventListener("change", function () {
      const value = parseInt(this.value);
      const min = parseInt(this.min);
      const max = parseInt(this.max);

      if (value < min) {
        this.value = min;
      } else if (value > max) {
        this.value = max;
      }
    });
  });

  // Add to cart confirmation
  const addToCartForms = document.querySelectorAll('form[action*="AddToCart"]');
  addToCartForms.forEach((form) => {
    form.addEventListener("submit", function (e) {
      const quantityInput = this.querySelector('input[name="quantity"]');
      if (quantityInput && parseInt(quantityInput.value) <= 0) {
        e.preventDefault();
        alert("Please enter a valid quantity.");
        return false;
      }
    });
  });

  // Smooth scrolling for anchor links
  document.querySelectorAll('a[href^="#"]').forEach((anchor) => {
    anchor.addEventListener("click", function (e) {
      e.preventDefault();
      const target = document.querySelector(this.getAttribute("href"));
      if (target) {
        target.scrollIntoView({
          behavior: "smooth",
          block: "start",
        });
      }
    });
  });

  // Product image hover effect
  const productImages = document.querySelectorAll(".card-img-top");
  productImages.forEach((img) => {
    img.addEventListener("mouseenter", function () {
      this.style.transform = "scale(1.05)";
    });

    img.addEventListener("mouseleave", function () {
      this.style.transform = "scale(1)";
    });
  });

  // Search form enhancement
  const searchForm = document.querySelector('form[action*="Products"]');
  if (searchForm) {
    const searchInput = searchForm.querySelector('input[name="searchTerm"]');
    if (searchInput) {
      searchInput.addEventListener("keyup", function () {
        if (this.value.length >= 3) {
          // Auto-submit search after 3 characters
          setTimeout(() => {
            searchForm.submit();
          }, 500);
        }
      });
    }
  }

  // Cart item removal confirmation
  const removeCartItemForms = document.querySelectorAll(
    'form[action*="RemoveFromCart"]'
  );
  removeCartItemForms.forEach((form) => {
    form.addEventListener("submit", function (e) {
      if (
        !confirm("Are you sure you want to remove this item from your cart?")
      ) {
        e.preventDefault();
        return false;
      }
    });
  });

  // Clear cart confirmation
  const clearCartForm = document.querySelector('form[action*="ClearCart"]');
  if (clearCartForm) {
    clearCartForm.addEventListener("submit", function (e) {
      if (
        !confirm(
          "Are you sure you want to clear your entire cart? This action cannot be undone."
        )
      ) {
        e.preventDefault();
        return false;
      }
    });
  }

  // Update cart quantity with debouncing
  let updateTimeout;
  const updateQuantityForms = document.querySelectorAll(
    'form[action*="UpdateQuantity"]'
  );
  updateQuantityForms.forEach((form) => {
    const quantityInput = form.querySelector('input[name="quantity"]');
    if (quantityInput) {
      quantityInput.addEventListener("change", function () {
        clearTimeout(updateTimeout);
        updateTimeout = setTimeout(() => {
          form.submit();
        }, 1000); // Wait 1 second after user stops typing
      });
    }
  });

  // Alert auto-dismiss
  const alerts = document.querySelectorAll(".alert");
  alerts.forEach((alert) => {
    setTimeout(() => {
      if (alert.classList.contains("alert-dismissible")) {
        const closeButton = alert.querySelector(".btn-close");
        if (closeButton) {
          closeButton.click();
        }
      }
    }, 5000); // Auto-dismiss after 5 seconds
  });

  // Mobile menu enhancement
  const navbarToggler = document.querySelector(".navbar-toggler");
  const navbarCollapse = document.querySelector(".navbar-collapse");

  if (navbarToggler && navbarCollapse) {
    // Close mobile menu when clicking on a link
    const navLinks = navbarCollapse.querySelectorAll(".nav-link");
    navLinks.forEach((link) => {
      link.addEventListener("click", () => {
        if (window.innerWidth < 768) {
          navbarCollapse.classList.remove("show");
        }
      });
    });
  }

  // Lazy loading for images (if supported)
  if ("IntersectionObserver" in window) {
    const imageObserver = new IntersectionObserver((entries, observer) => {
      entries.forEach((entry) => {
        if (entry.isIntersecting) {
          const img = entry.target;
          img.src = img.dataset.src || img.src;
          img.classList.remove("lazy");
          imageObserver.unobserve(img);
        }
      });
    });

    document.querySelectorAll("img[data-src]").forEach((img) => {
      imageObserver.observe(img);
    });
  }
});

// Utility functions
function formatCurrency(amount) {
  return new Intl.NumberFormat("en-US", {
    style: "currency",
    currency: "USD",
  }).format(amount);
}

function updateCartCount(count) {
  const cartCountElement = document.getElementById("cart-count");
  if (cartCountElement) {
    cartCountElement.textContent = count;
  }
}

// Export functions for use in other scripts
window.ShopBuddy = {
  formatCurrency,
  updateCartCount,
};
