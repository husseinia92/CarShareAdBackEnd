$(function () {
    let $email = $("#LeadContactUsDto_Email");
    let $phone = $("#LeadContactUsDto_Phone");
    let $emailVald = $("#email-validation").hide().removeClass("d-none");
    let $emailValdFormat = $("#email-validation-Format").hide().removeClass("d-none");
    let $phoneVald = $("#phone-validation").hide().removeClass("d-none");
    let $phoneValdFormat = $("#phone-validation-Format").hide().removeClass("d-none");

    const emailFormatRegex = /^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$/;
    const phoneFormatRegex = /^(079|078|077)\d{7}$/;

    $phone.on("input", function () {
        let phoneValue = $(this).val();

        if (!phoneValue) {
            $phoneVald.show();
            $phoneValdFormat.hide();
        }
        else if (!phoneFormatRegex.test(phoneValue)) {
            $phoneValdFormat.show();
            $phoneVald.hide();
        }

        if (phoneFormatRegex.test(phoneValue)) {
            $phoneValdFormat.hide();
        }
        if (phoneValue) {
            $phoneVald.hide();
        }
    });

    $email.on("input", function () {
        let emailValue = $email.val();

        if (!emailValue) {
            $emailVald.show();
            $emailValdFormat.hide();
        }
        else if (!emailFormatRegex.test(emailValue)) {
            $emailValdFormat.show();
            $emailVald.hide();
        }

        if (emailFormatRegex.test(emailValue)) {
            $emailValdFormat.hide();
        }
        if (emailValue) {
            $emailVald.hide();
        }
    });

    $(".contact-chk").on("change", function () {
        let $this = $(this);
        $emailVald.hide();
        $phoneVald.hide();
        if ($this.val() === 'Email') {
            $phone.closest(".row").removeClass("d-none").slideUp(function () {
                $email.closest(".row").hide().removeClass("d-none").slideDown();
            });
        } else {
            $email.closest(".row").removeClass("d-none").slideUp(function () {
                $phone.closest(".row").hide().removeClass("d-none").slideDown();
            });
        }
    });

    $("#contact-form").on("submit", function () {
        var $button = $("#btn-submit");
        $button.attr('disabled', true);
        let $contact = $(".contact-chk:checked");

        if ($contact.val() === 'Email') {
            let emailValue = $email.val();
            if (!emailValue) {
                $emailVald.show();
                $button.attr('disabled', false);
                return false;
            }
            else {
                $emailVald.hide();
            }

            if (!emailFormatRegex.test(emailValue)) {
                $emailValdFormat.show();
                $button.attr('disabled', false);
                return false;
            }
            else {
                $emailValdFormat.hide();
            }
        }

        if ($contact.val() === 'Phone') {
            let phoneValue = $phone.val();
            if (!phoneValue) {
                $phoneVald.show();
                $button.attr('disabled', false);
                return false;
            }
            else {
                $phoneVald.hide();
            }

            if (!phoneFormatRegex.test(phoneValue)) {
                $phoneValdFormat.show();
                $button.attr('disabled', false);
                return false;
            }
            else {
                $phoneValdFormat.hide();
            }
        }
    });
});
