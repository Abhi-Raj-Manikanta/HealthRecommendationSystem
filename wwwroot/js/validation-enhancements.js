$(document).ready(function () {
    // Real-time validation for all inputs and selects
    $('input, select').on('change input blur', function () {
        validateElement($(this));
    });

    // Custom cross-field validation for Blood Pressure
    $('#BloodPressureSystolic, #BloodPressureDiastolic').on('input change blur', function () {
        const systolic = parseInt($('#BloodPressureSystolic').val());
        const diastolic = parseInt($('#BloodPressureDiastolic').val());

        if (!isNaN(systolic) && !isNaN(diastolic)) {
            const diastoicInput = $('#BloodPressureDiastolic');
            const systolicInput = $('#BloodPressureSystolic');
            
            if (systolic <= diastolic) {
                setInvalid(diastoicInput, "Diastolic pressure must be lower than systolic pressure");
                setInvalid(systolicInput, "Systolic pressure must be higher than diastolic pressure");
            } else {
                // Only clear if they were specifically invalid because of this rule
                if (diastoicInput.next('.invalid-feedback.cv-custom').length > 0) {
                    clearCustomInvalid(diastoicInput);
                    validateElement(diastoicInput);
                }
                if (systolicInput.next('.invalid-feedback.cv-custom').length > 0) {
                    clearCustomInvalid(systolicInput);
                    validateElement(systolicInput);
                }
            }
        }
    });

    function validateElement(el) {
        // Skip if it has a custom error currently
        if (el.next('.invalid-feedback.cv-custom').length > 0) return;

        setTimeout(() => {
            if (el.hasClass('input-validation-error')) {
                el.addClass('is-invalid').removeClass('is-valid');
            } else if (el.val() && !el.hasClass('input-validation-error')) {
                // Only mark as valid if it has a value and no error
                el.addClass('is-valid').removeClass('is-invalid');
            } else {
                el.removeClass('is-invalid is-valid');
            }
        }, 50);
    }

    function setInvalid(el, message) {
        el.addClass('is-invalid').removeClass('is-valid');
        clearCustomInvalid(el);
        el.after(`<div class="invalid-feedback cv-custom d-block">${message}</div>`);
    }

    function clearCustomInvalid(el) {
        el.next('.invalid-feedback.cv-custom').remove();
    }
});
