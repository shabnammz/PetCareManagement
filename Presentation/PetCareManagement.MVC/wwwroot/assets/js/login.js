
	document.addEventListener('DOMContentLoaded', function () {
			// Tab Switching
			const tabButtons = document.querySelectorAll('.auth-tab-btn');
	const forms = document.querySelectorAll('.auth-form');

			tabButtons.forEach(button => {
		button.addEventListener('click', function () {
			const tabName = this.getAttribute('data-tab');
			switchTab(tabName);
		});
			});

	// Switch Tab via Link
	const switchTabLinks = document.querySelectorAll('.switch-tab');
			switchTabLinks.forEach(link => {
		link.addEventListener('click', function (e) {
			e.preventDefault();
			const tabName = this.getAttribute('data-tab');
			switchTab(tabName);
		});
			});

	function switchTab(tabName) {
		// Hide all forms
		forms.forEach(form => form.classList.remove('active'));

				// Remove active class from buttons
				tabButtons.forEach(btn => btn.classList.remove('active'));

	// Show selected form
	if (tabName === 'login') {
		document.getElementById('loginForm').classList.add('active');
				} else if (tabName === 'register') {
		document.getElementById('registerForm').classList.add('active');
				}

	// Add active class to clicked button
	document.querySelector(`[data-tab="${tabName}"]`).classList.add('active');

	// Scroll to top smoothly
	document.querySelector('.auth-wrapper').scrollIntoView({behavior: 'smooth', block: 'start' });
			}

	// Registration Type Selection
	const regTypeOptions = document.querySelectorAll('.reg-type-option');
	const customerForm = document.getElementById('customerForm');
	const providerForm = document.getElementById('providerForm');

			regTypeOptions.forEach(option => {
		option.addEventListener('click', function () {
			const type = this.getAttribute('data-type');

			// Remove active class from all options
			regTypeOptions.forEach(opt => opt.classList.remove('active'));

			// Add active class to clicked option
			this.classList.add('active');

			// Hide all forms
			customerForm.classList.remove('active');
			providerForm.classList.remove('active');

			// Show selected form
			if (type === 'customer') {
				customerForm.classList.add('active');
			} else if (type === 'provider') {
				providerForm.classList.add('active');
			}
		});
			});

	// Form Validation and Submission
	const loginForm = document.getElementById('loginForm');
	const registerForm = document.getElementById('registerForm');

	loginForm.addEventListener('submit', function (e) {
		e.preventDefault();
	handleLogin();
			});

	registerForm.addEventListener('submit', function (e) {
		e.preventDefault();
	handleRegister();
			});

	function handleLogin() {
				const email = document.getElementById('login-email').value.trim();
	const password = document.getElementById('login-password').value.trim();

	if (!email || !password) {
		alert('Please fill in all fields');
	return;
				}

	if (!validateEmail(email)) {
		alert('Please enter a valid email address');
	return;
				}

	// Here you would normally send data to backend
	console.log('Login Data:', {email, password});
	alert('Login form submitted! (This is a demo)');
	loginForm.reset();
			}

	function handleRegister() {
				const activeCustomerForm = customerForm.classList.contains('active');
	let isValid = true;

	if (activeCustomerForm) {
					const fullname = document.getElementById('customer-fullname').value.trim();
	const email = document.getElementById('customer-email').value.trim();
	const phone = document.getElementById('customer-phone').value.trim();
	const pettype = document.getElementById('customer-pettype').value;
	const address = document.getElementById('customer-address').value.trim();
	const password = document.getElementById('customer-password').value.trim();
	const confirmPassword = document.getElementById('customer-confirm-password').value.trim();
	const termsCheckbox = document.getElementById('customer-terms').checked;

	if (!fullname || !email || !phone || !pettype || !address || !password || !confirmPassword) {
		alert('Please fill in all fields');
	isValid = false;
					} else if (!validateEmail(email)) {
		alert('Please enter a valid email address');
	isValid = false;
					} else if (password !== confirmPassword) {
		alert('Passwords do not match');
	isValid = false;
					} else if (!termsCheckbox) {
		alert('Please agree to the Terms & Conditions');
	isValid = false;
					}

	if (isValid) {
		console.log('Customer Registration Data:', {
			fullname, email, phone, pettype, address, password
		});
	alert('Customer account registration submitted! (This is a demo)');
	registerForm.reset();
	resetRegistrationForm();
					}
				} else {
					const fullname = document.getElementById('provider-fullname').value.trim();
	const businessname = document.getElementById('provider-businessname').value.trim();
	const email = document.getElementById('provider-email').value.trim();
	const phone = document.getElementById('provider-phone').value.trim();
	const servicetype = document.getElementById('provider-servicetype').value;
	const experience = document.getElementById('provider-experience').value;
	const address = document.getElementById('provider-address').value.trim();
	const license = document.getElementById('provider-license').value.trim();
	const description = document.getElementById('provider-description').value.trim();
	const password = document.getElementById('provider-password').value.trim();
	const confirmPassword = document.getElementById('provider-confirm-password').value.trim();
	const termsCheckbox = document.getElementById('provider-terms').checked;

	if (!fullname || !businessname || !email || !phone || !servicetype || !experience || !address || !license || !description || !password || !confirmPassword) {
		alert('Please fill in all fields');
	isValid = false;
					} else if (!validateEmail(email)) {
		alert('Please enter a valid email address');
	isValid = false;
					} else if (password !== confirmPassword) {
		alert('Passwords do not match');
	isValid = false;
					} else if (!termsCheckbox) {
		alert('Please agree to the Terms & Conditions');
	isValid = false;
					}

	if (isValid) {
		console.log('Provider Registration Data:', {
			fullname, businessname, email, phone, servicetype, experience, address, license, description, password
		});
	alert('Service Provider account registration submitted! (This is a demo)');
	registerForm.reset();
	resetRegistrationForm();
					}
				}
			}

	function validateEmail(email) {
				const re = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
	return re.test(email);
			}

	function resetRegistrationForm() {
		// Reset to customer form as default
		regTypeOptions[0].click();
			}

	// Mobile menu toggle
	const menuBtn = document.getElementById('menu-btn');
	if (menuBtn) {
		menuBtn.addEventListener('click', function () {
			document.querySelector('.main-menu').classList.toggle('active');
		});
			}

	// Cart toggle
	const cartIcon = document.querySelector('.cart-icon');
	if (cartIcon) {
		cartIcon.addEventListener('click', function (e) {
			e.preventDefault();
		});
			}
		});
