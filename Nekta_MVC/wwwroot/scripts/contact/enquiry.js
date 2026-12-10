$(document).ready(function () {


     $('#Interest').on('change', function () {
        var interestName = $(this).find('option:selected').text();

        $('#InterestName').val(
            $(this).val() ? interestName : ''
        );
    });

    $('#City').on('change', function () {
    var cityName = $(this).find('option:selected').text();

    $('#CityName').val(
        $(this).val() ? cityName : ''
    );
});



    $(document).on("submit", "#contactForm", function (e) {
        e.preventDefault();

        if (!validateContactForm())
            return;

        $.ajax({
            url: $(this).attr("action"),
            type: "POST",
            data: $(this).serialize(),
            beforeSend: function () {
                $("#contactForm button[type='submit']")
                    .prop("disabled", true)
                    .text("Sending...");
            },
            success: function (response) {

                $("#contactForm button[type='submit']")
                    .prop("disabled", false)
                    .html('<span>Send enquiry</span><img src="/Assets/images/arrows/creamarrow-long-right.png" alt="">');

                if (response.status) {

                    // Option 1 - Reset the form
                    $("#contactForm")[0].reset();
                    if (typeof grecaptcha !== "undefined") {
                        grecaptcha.reset();
                    }

                    $(".cu-field-error").text("");
                    $("#captchaError").text("");

                    $("#contactMessage")
                        .empty()
                        .append($('<div class="cu-form-alert cu-form-alert--success"></div>').text(response.message || ""));

                    $('html, body').animate({
                        scrollTop: $("#contactMessage").offset().top - 100
                    }, 500);

                }
                else {
                    if (typeof grecaptcha !== "undefined") {
                        grecaptcha.reset();
                    }

                    if (response.errors) {
                        Object.keys(response.errors).forEach(function (key) {
                            $('[data-valmsg-for="' + key + '"]').text(response.errors[key]);
                        });
                    }

                    $("#contactMessage")
                        .empty()
                        .append($('<div class="cu-form-alert cu-form-alert--error"></div>').text(response.message || "Please correct the highlighted fields and try again."));
                }
            },
            error: function () {

                $("#contactForm button[type='submit']")
                    .prop("disabled", false)
                    .html('<span>Send enquiry</span><img src="/Assets/images/arrows/creamarrow-long-right.png" alt="">');

                $("#contactMessage").html(
                    `<div class="cu-form-alert cu-form-alert--error">
                        Something went wrong. Please try again.
                    </div>`
                );
            }
        });

    });





    function containsHtmlOrScript(value) {
        if (!value) return false;
        return /[<>`]|<\/?\s*\w+|javascript\s*:|vbscript\s*:|on\w+\s*=/i.test(value);
    }

    function validateContactForm() {

        $(".cu-field-error").text("");
        $("#captchaError").text("");
        $("#contactMessage").empty();
    
        let isValid = true;
    
        // Full Name
        let fullName = $("#FullName").val().trim();
        if (fullName === "") {
            $('[data-valmsg-for="FullName"]').text("Please enter your full name.");
            isValid = false;
        } else if (fullName.length < 2 || fullName.length > 100) {
            $('[data-valmsg-for="FullName"]').text("Name must be between 2 and 100 characters.");
            isValid = false;
        } else if (!/^[A-Za-z][A-Za-z\s.]*$/.test(fullName) || containsHtmlOrScript(fullName)) {
            $('[data-valmsg-for="FullName"]').text("Only alphabets, spaces and '.' are allowed.");
            isValid = false;
        }

        // Designation
        let designation = $("#Designation").val().trim();
        if (designation === "") {
            $('[data-valmsg-for="Designation"]').text("Please enter your designation.");
            isValid = false;
        } else if (designation.length < 2 || designation.length > 100) {
            $('[data-valmsg-for="Designation"]').text("Designation must be between 2 and 100 characters.");
            isValid = false;
        } else if (!/^[a-zA-Z0-9][a-zA-Z0-9\s.&'/()-]*$/.test(designation) || containsHtmlOrScript(designation)) {
            $('[data-valmsg-for="Designation"]').text("Designation contains invalid characters.");
            isValid = false;
        }
    
        // Organisation
        let organisation = $("#Organisation").val().trim();
        if (organisation === "") {
            $('[data-valmsg-for="Organisation"]').text("Please enter your organisation name.");
            isValid = false;
        } else if (organisation.length < 2 || organisation.length > 200) {
            $('[data-valmsg-for="Organisation"]').text("Organisation name must be between 2 and 200 characters.");
            isValid = false;
        } else if (!/^[a-zA-Z0-9][a-zA-Z0-9\s.&,'()/+-]*$/.test(organisation) || containsHtmlOrScript(organisation)) {
            $('[data-valmsg-for="Organisation"]').text("Organisation name contains invalid characters.");
            isValid = false;
        }
    
        // Email
        let email = $("#Email").val().trim();
        const emailRegex = /^[a-zA-Z0-9._%+-]{2,}@(?:[a-zA-Z0-9-]{2,}\.)+[a-zA-Z]{2,}$/;

        if (email === "") {
            $('[data-valmsg-for="Email"]').text("Please enter your work email.");
            isValid = false;
        }
        else if (!emailRegex.test(email) || email.length > 150 || containsHtmlOrScript(email)) {
            $('[data-valmsg-for="Email"]').text("Please enter a valid email address.");
            isValid = false;
        }
    
        // Phone
        let phone = $("#Phone").val().trim();
        if (phone !== "") {
            let cleanPhone = phone.replace(/[\s()-]/g, "");
            const phoneRegex = /^\+?[1-9]\d{6,14}$/;
        
            if (!phoneRegex.test(cleanPhone) || phone.length > 20 || containsHtmlOrScript(phone)) {
                $('[data-valmsg-for="Phone"]').text("Please enter a valid contact number.");
                isValid = false;
            }
        }
    
        // City
        if ($("#City").val() === "") {
            $('[data-valmsg-for="City"]').text("Please select your city.");
            isValid = false;
        }
    
        // Interest
        if ($("#Interest").val() === "") {
            $('[data-valmsg-for="Interest"]').text("Please select an area of interest.");
            isValid = false;
        }

        // Message - reject HTML/scripts even though optional
        let message = $("#Message").val().trim();
        if (message !== "") {
            if (message.length > 1000) {
                $('[data-valmsg-for="Message"]').text("Message cannot exceed 1000 characters.");
                isValid = false;
            } else if (containsHtmlOrScript(message)) {
                $('[data-valmsg-for="Message"]').text("HTML or scripts are not allowed in the message.");
                isValid = false;
            }
        }
    
        // Consent
        if (!$("#Consent").prop("checked")) {
            $('[data-valmsg-for="Consent"]').text("Please accept the consent.");
            isValid = false;
        }

        var recaptchaResponse = (typeof grecaptcha !== "undefined") ? grecaptcha.getResponse() : "";
        if (!recaptchaResponse) {
            $("#captchaError").text("Please complete the captcha.");
            isValid = false;
        }
    
        return isValid;
    }

});