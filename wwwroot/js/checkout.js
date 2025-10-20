document.addEventListener('DOMContentLoaded', function () {
    
    const phoneNumber = document.getElementById('phoneNumber');
    if (phoneNumber) {
        phoneNumber.addEventListener('input', function (e) {
            let value = e.target.value.replace(/\s/g, '');

            
            value = value.replace(/[^\d+]/g, '');

           
            if (value.startsWith('+') && value.length > 1) {
                let formatted = '+';
                let digits = value.substring(1);

                
                if (digits.length > 0) {
                    formatted += digits.substring(0, 3);
                }
                
                if (digits.length > 3) {
                    formatted += ' ' + digits.substring(3, 5);
                }
                
                if (digits.length > 5) {
                    formatted += ' ' + digits.substring(5, 8);
                }
                
                if (digits.length > 8) {
                    formatted += ' ' + digits.substring(8, 12);
                }

                e.target.value = formatted;
            } else if (value.length > 0 && !value.startsWith('+')) {
                e.target.value = '+' + value;
            } else {
                e.target.value = value;
            }
        });

        
        phoneNumber.addEventListener('blur', function () {
            const value = this.value.replace(/\s/g, '');
            
            const phoneRegex = /^\+\d{3}\d{8,10}$/;

            if (value && !phoneRegex.test(value)) {
                this.setCustomValidity('Unesite važeći broj telefona (format: +XXX XX XXX XXXX)');
                this.classList.add('invalid');
            } else {
                this.setCustomValidity('');
                this.classList.remove('invalid');
            }
        });

        phoneNumber.addEventListener('input', function () {
            this.setCustomValidity('');
            this.classList.remove('invalid');
        });
    }

    
    const cardNumber = document.getElementById('cardNumber');
    if (cardNumber) {
        cardNumber.addEventListener('input', function (e) {
            let value = e.target.value.replace(/\s/g, '');
            
            value = value.replace(/\D/g, '');
            let formattedValue = value.match(/.{1,4}/g)?.join(' ') || value;
            e.target.value = formattedValue;
        });

        cardNumber.addEventListener('blur', function () {
            const value = this.value.replace(/\s/g, '');
            if (value.length !== 16) {
                this.setCustomValidity('Broj kartice mora imati 16 znamenki');
                this.classList.add('invalid');
            } else {
                this.setCustomValidity('');
                this.classList.remove('invalid');
            }
        });

        cardNumber.addEventListener('input', function () {
            this.setCustomValidity('');
        });
    }

    const expiryDate = document.getElementById('expiryDate');
    if (expiryDate) {
        expiryDate.addEventListener('input', function (e) {
            let value = e.target.value.replace(/\D/g, '');
            if (value.length >= 2) {
                value = value.substring(0, 2) + '/' + value.substring(2, 4);
            }
            e.target.value = value;
        });

        expiryDate.addEventListener('blur', function () {
            const value = this.value;
            const dateRegex = /^(0[1-9]|1[0-2])\/\d{2}$/;

            if (!dateRegex.test(value)) {
                this.setCustomValidity('Format mora biti MM/GG');
                this.classList.add('invalid');
            } else {
               
                const month = parseInt(value.split('/')[0]);
                if (month < 1 || month > 12) {
                    this.setCustomValidity('Mjesec mora biti između 01 i 12');
                    this.classList.add('invalid');
                } else {
                    this.setCustomValidity('');
                    this.classList.remove('invalid');
                }
            }
        });

        expiryDate.addEventListener('input', function () {
            this.setCustomValidity('');
        });
    }

    
    const cvv = document.getElementById('cvv');
    if (cvv) {
        cvv.addEventListener('input', function (e) {
            e.target.value = e.target.value.replace(/\D/g, '');
        });

        cvv.addEventListener('blur', function () {
            if (this.value.length !== 3) {
                this.setCustomValidity('CVV mora imati 3 znamenke');
                this.classList.add('invalid');
            } else {
                this.setCustomValidity('');
                this.classList.remove('invalid');
            }
        });

        cvv.addEventListener('input', function () {
            this.setCustomValidity('');
        });
    }

    
    const lastFourDigits = document.querySelector('input[name="LastFourDigits"]');
    if (lastFourDigits) {
        lastFourDigits.addEventListener('input', function (e) {
            e.target.value = e.target.value.replace(/\D/g, '');
        });

        lastFourDigits.addEventListener('blur', function () {
            if (this.value.length !== 4) {
                this.setCustomValidity('Unesite točno 4 znamenke');
                this.classList.add('invalid');
            } else {
                this.setCustomValidity('');
                this.classList.remove('invalid');
            }
        });

        lastFourDigits.addEventListener('input', function () {
            this.setCustomValidity('');
        });
    }

    
    const form = document.getElementById('checkoutForm');
    if (form) {
        const inputs = form.querySelectorAll('input[required]:not(#phoneNumber):not(#cardNumber):not(#expiryDate):not(#cvv), select[required]');

        inputs.forEach(input => {
            input.addEventListener('blur', function () {
                if (!this.validity.valid) {
                    this.classList.add('invalid');
                } else {
                    this.classList.remove('invalid');
                }
            });

            input.addEventListener('input', function () {
                if (this.validity.valid) {
                    this.classList.remove('invalid');
                }
            });
        });

        
        form.addEventListener('submit', function (e) {
            const allInputs = form.querySelectorAll('input[required], select[required]');
            let isValid = true;

            allInputs.forEach(input => {
                if (!input.validity.valid || input.classList.contains('invalid')) {
                    input.classList.add('invalid');
                    isValid = false;
                }
            });

            if (!isValid) {
                e.preventDefault();
                
                const firstInvalid = form.querySelector('.invalid');
                if (firstInvalid) {
                    firstInvalid.scrollIntoView({ behavior: 'smooth', block: 'center' });
                    firstInvalid.focus();
                }
            }
        });
    }
});