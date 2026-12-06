// Tim cac o nhap lieu trong HTML bang id.
const email = document.getElementById('email');
const phone = document.getElementById('phone');
const username = document.getElementById('username');
const password = document.getElementById('password');
const confirmPassword = document.getElementById('confirm_password');

// Tim cac phan tu dung de hien loi.
const emailError = document.getElementById('emailError');
const phoneError = document.getElementById('phoneError');
const usernameError = document.getElementById('usernameError');
const passwordError = document.getElementById('passwordError');
const confirmPasswordError = document.getElementById('confirmPasswordError');
// Tim bieu mau dang ky.
const registerForm = document.getElementById('registerForm');

// Chi tiep tuc neu form ton tai tren trang.
if (registerForm) {
    // Dang ky ham chay khi form duoc gui.
    registerForm.addEventListener('submit', function (event) {
        // Mac dinh xem du lieu la hop le.
        let isValid = true;

        // Xoa thong bao loi tu lan gui truoc.
        emailError.textContent = '';
        phoneError.textContent = '';
        usernameError.textContent = '';
        passwordError.textContent = '';
        confirmPasswordError.textContent = '';

        // Lay email va bo khoang trang dau/cuoi.
        const emailValue = email.value.trim();

        // Bao loi neu email rong hoac khong chua @.
        if (emailValue === '' || !emailValue.includes('@')) {
            emailError.style.color = 'red';
            emailError.textContent = 'Vui lòng nhập email hợp lệ';
            isValid = false;
        }

        // Kiem tra so dien thoai gom dung 10 chu so.
        if (!/^\d{10}$/.test(phone.value.trim())) {
            phoneError.style.color = 'red';
            phoneError.textContent = 'Số điện thoại phải có đúng 10 chữ số.';
            isValid = false;
        }

        // Kiem tra ten dang nhap co bi rong khong.
        if (username.value.trim() === '') {
            usernameError.style.color = 'red';
            usernameError.textContent = 'Vui lòng nhập tên đăng nhập.';
            isValid = false;
        }

        // Kiem tra mat khau rong hoac ngan hon 8 ky tu.
        if (password.value.trim() === '' || password.value.length < 8) {
            passwordError.style.color = 'red';
            passwordError.textContent = 'Mật khẩu cần có ít nhất 8 ký tự.';
            isValid = false;
        }

        // Kiem tra hai o mat khau co giong nhau khong.
        if (confirmPassword.value !== password.value) {
            confirmPasswordError.style.color = 'red';
            confirmPasswordError.textContent = 'Mật khẩu xác nhận không khớp.';
            isValid = false;
        }

        // Neu co loi thi ngan trinh duyet gui form.
        if (!isValid) {
            event.preventDefault();
        }   
    // Dong ham xu ly su kien submit.
    });
// Dong khoi kiem tra form ton tai.
}
