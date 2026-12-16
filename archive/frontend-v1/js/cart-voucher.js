// The static cart uses the WashUp demo rules for estimates.
(() => {
  const form = document.querySelector('#cart-voucher-form');
  const input = document.querySelector('#cart-voucher-code');
  const message = document.querySelector('#cart-voucher-message');
  const shipping = document.querySelector('#cart-shipping-fee');
  const discount = document.querySelector('#cart-discount');
  const total = document.querySelector('#cart-final-total');

  const vouchers = new Map([
    ['GIAM10', { min: 0, discount: amount => Math.min(amount * 0.1, 50000) }],
    ['GIAM20K', { min: 150000, discount: () => 20000 }],
    ['FREESHIP', { min: 200000, discount: () => 0, freeShipping: true }]
  ]);

  let subtotal = 0;
  let appliedCode = '';

  function updatePreview() {
    const baseFee = subtotal === 0 || subtotal >= 300000 ? 0 : subtotal < 100000 ? 30000 : 20000;
    let shippingFee = baseFee;
    let discountAmount = 0;
    let error = '';

    const voucher = vouchers.get(appliedCode);
    if (appliedCode && !voucher) {
      error = 'Mã voucher không tồn tại trong bản thử.';
    } else if (voucher && subtotal < voucher.min) {
      error = 'Tiền dịch vụ cần đạt ' + formatMoney(voucher.min) + ' để áp mã này.';
    } else if (voucher) {
      shippingFee = voucher.freeShipping ? 0 : baseFee;
      discountAmount = voucher.discount(subtotal);
    }

    message.classList.toggle('cart-voucher-errors', Boolean(error));
    message.textContent = error || (voucher ? 'Đã áp dụng thử ' + appliedCode + '.' : '');
    shipping.textContent = formatMoney(shippingFee);
    discount.textContent = formatMoney(discountAmount);
    total.textContent = formatMoney(subtotal + shippingFee - discountAmount);
  }

  document.querySelector('#cart-items').addEventListener('washup:cart-rendered', event => {
    subtotal = event.detail;
    if (subtotal === 0) {
      appliedCode = '';
      input.value = '';
    }
    updatePreview();
  });

  form.addEventListener('submit', event => {
    event.preventDefault();
    appliedCode = input.value.trim().toUpperCase();
    updatePreview();
  });

  form.addEventListener('reset', () => {
    appliedCode = '';
    updatePreview();
  });
})();
