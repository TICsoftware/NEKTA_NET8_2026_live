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

                    $("#contactMessage").html(
                        `<div class="cu-form-alert cu-form-alert--success">
                            ${response.message}
                        </div>`
                    );

                    $('html, body').animate({
                        scrollTop: $("#contactMessage").offset().top - 100
                    }, 500);

                }
                else {
                    if (typeof grecaptcha !== "undefined") {
                        grecaptcha.reset();
                    }

                    $("#contactMessage").html(
                        `<div class="cu-form-alert cu-form-alert--error">
                            ${response.message}
                        </div>`
                    );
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





    function validateContactForm() {

        $(".cu-field-error").text("");
        $("#captchaError").text("");
    
        let isValid = true;
    
        // Full Name
        let fullName = $("#FullName").val().trim();
        if (fullName === "") {
            $('[data-valmsg-for="FullName"]').text("Please enter your full name.");
            isValid = false;
        } else if (!/^[A-Za-z][A-Za-z\s.]*$/.test(fullName)) {
            $('[data-valmsg-for="FullName"]').text("Only alphabets, spaces and '.' are allowed.");
            isValid = false;
        }

         // Organisation
         let designation = $("#Designation").val().trim();
         if (designation === "") {
             $('[data-valmsg-for="Designation"]').text("Please enter your designation name.");
             isValid = false;
         }
    
        // Organisation
        let organisation = $("#Organisation").val().trim();
        if (organisation === "") {
            $('[data-valmsg-for="Organisation"]').text("Please enter your organisation name.");
            isValid = false;
        }
    
        // Email
        let email = $("#Email").val().trim();

        const emailRegex = /^[a-zA-Z0-9.!#$%&'*+/=?^_`{|}~-]+@[a-zA-Z0-9](?:[a-zA-Z0-9-]*[a-zA-Z0-9])?(?:\.[a-zA-Z0-9](?:[a-zA-Z0-9-]*[a-zA-Z0-9])?)*\.[a-zA-Z]{2,}$/;

        if (email === "") {
            $('[data-valmsg-for="Email"]').text("Please enter your work email.");
            isValid = false;
        }
        else if (!emailRegex.test(email) || email.length > 254) {
            $('[data-valmsg-for="Email"]').text("Please enter a valid email address.");
            isValid = false;
        }
        else {
            $('[data-valmsg-for="Email"]').text("");
        }
    
        // Phone
        let phone = $("#Phone").val().trim();

        if (phone != "") {
            
            // Remove spaces, hyphens, and parentheses
            let cleanPhone = phone.replace(/[\s()-]/g, "");
        
            // International format: + followed by 7-15 digits, or 7-15 digits without +
            const phoneRegex = /^\+?[1-9]\d{6,14}$/;
        
            if (!phoneRegex.test(cleanPhone)) {
                $('[data-valmsg-for="Phone"]').text("Please enter a valid international phone number.");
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