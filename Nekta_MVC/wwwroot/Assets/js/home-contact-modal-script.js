$(document).ready(function () {

    var homeFieldRules = {
        FullName: {
            strip: /[^A-Za-z\s.]/g,
            isInvalidChar: function (ch) { return /[^A-Za-z\s.]/.test(ch); },
            message: "Only alphabets, spaces and '.' are allowed."
        },
        Organisation: {
            strip: /[^a-zA-Z0-9\s.&,'()/+-]/g,
            isInvalidChar: function (ch) { return /[^a-zA-Z0-9\s.&,'()/+-]/.test(ch); },
            message: "Organisation name contains invalid characters."
        },
        Email: {
            strip: /[^a-zA-Z0-9._%+\-@]/g,
            isInvalidChar: function (ch) { return /[^a-zA-Z0-9._%+\-@]/.test(ch); },
            message: "Email contains invalid characters."
        },
        Phone: {
            strip: /[^0-9+\s\-]/g,
            isInvalidChar: function (ch) { return /[^0-9+\s\-]/.test(ch); },
            message: "Only digits, spaces, '+' and '-' are allowed."
        },
        Message: {
            strip: /[<>`]/g,
            isInvalidChar: function (ch) { return /[<>`]/.test(ch); },
            message: "HTML or scripts are not allowed in the message."
        }
    };

    function setHomeFieldError(fieldName, message) {
        var $error = $('#homeContactForm [data-valmsg-for="' + fieldName + '"]');
        $error.text(message || "");
    }

    function sanitizeHomeField($input, showError) {
        var fieldName = $input.attr("name") || $input.attr("id");
        var rule = homeFieldRules[fieldName];
        if (!rule) return;

        var original = $input.val() || "";
        var cleaned = original.replace(rule.strip, "");

        if (cleaned !== original) {
            var start = $input[0].selectionStart;
            var removed = original.length - cleaned.length;

            $input.val(cleaned);

            if (typeof start === "number") {
                var nextPos = Math.max(0, start - removed);
                try {
                    $input[0].setSelectionRange(nextPos, nextPos);
                } catch (e) { /* ignore for unsupported input types */ }
            }

            if (showError !== false)
                setHomeFieldError(fieldName, rule.message);
        } else if (showError !== false) {
            setHomeFieldError(fieldName, "");
        }
    }

    $('#homeContactForm').on('keypress', 'input[type="text"], input[type="email"], input[type="tel"], textarea', function (e) {
        var fieldName = $(this).attr("name") || $(this).attr("id");
        var rule = homeFieldRules[fieldName];
        if (!rule) return;

        if (e.ctrlKey || e.metaKey || e.which < 32)
            return;

        var ch = String.fromCharCode(e.which);
        if (rule.isInvalidChar(ch)) {
            e.preventDefault();
            setHomeFieldError(fieldName, rule.message);
        }
    });

    $('#homeContactForm').on('input paste', 'input[type="text"], input[type="email"], input[type="tel"], textarea', function () {
        var $input = $(this);
        setTimeout(function () {
            sanitizeHomeField($input, true);
        }, 0);
    });

    $('#homeContactForm').on('blur', 'input[type="text"], input[type="email"], input[type="tel"], textarea', function () {
        sanitizeHomeField($(this), true);
    });

    $(document).on("submit", "#homeContactForm", function (e) {
        e.preventDefault();

        if (!validateHomeContactForm())
            return;

        var $form = $(this);

        $.ajax({
            url: $form.attr("action"),
            type: "POST",
            data: $form.serialize(),
            beforeSend: function () {
                $form.find("button[type='submit']")
                    .prop("disabled", true)
                    .find("span").first().text("Sending...");
            },
            success: function (response) {

                $form.find("button[type='submit']")
                    .prop("disabled", false)
                    .html('<span>Send Enquiry</span><span aria-hidden="true">&rarr;</span>');

                if (response.status) {

                    $form[0].reset();
                    $form.find(".field-error").text("");
                    resetHomeCaptcha();

                    $("#homeContactMessage")
                        .empty()
                        .append($('<div class="modal-alert modal-alert--success"></div>').text(response.message || ""));

                } else {
                    resetHomeCaptcha();
                    if (response.errors) {
                        Object.keys(response.errors).forEach(function (key) {
                            $form.find('[data-valmsg-for="' + key + '"]').text(response.errors[key]);
                        });
                    }
                    $("#homeContactMessage")
                        .empty()
                        .append($('<div class="modal-alert modal-alert--error"></div>').text(response.message || "Please correct the highlighted fields and try again."));
                }
            },
            error: function () {

                $form.find("button[type='submit']")
                    .prop("disabled", false)
                    .html('<span>Send Enquiry</span><span aria-hidden="true">&rarr;</span>');

                $("#homeContactMessage").html(
                    `<div class="modal-alert modal-alert--error">Something went wrong. Please try again.</div>`
                );
            }
        });

    });


    function containsHtmlOrScript(value) {
        if (!value) return false;
        return /[<>`]|<\/?\s*\w+|javascript\s*:|vbscript\s*:|on\w+\s*=/i.test(value);
    }

    function validateHomeContactForm() {

        var $form = $("#homeContactForm");
        $form.find(".field-error").text("");
        $("#captchaError").text("");
        $("#homeContactMessage").empty();

        let isValid = true;

        // Full Name
        let fullName = $form.find("#FullName").val().trim();
        if (fullName === "") {
            $form.find('[data-valmsg-for="FullName"]').text("Please enter your full name.");
            isValid = false;
        } else if (fullName.length < 2 || fullName.length > 100) {
            $form.find('[data-valmsg-for="FullName"]').text("Name must be between 2 and 100 characters.");
            isValid = false;
        } else if (!/^[A-Za-z][A-Za-z\s.]*$/.test(fullName) || containsHtmlOrScript(fullName)) {
            $form.find('[data-valmsg-for="FullName"]').text("Only alphabets, spaces and '.' are allowed.");
            isValid = false;
        }

        // Organisation
        let organisation = $form.find("#Organisation").val().trim();
        if (organisation === "") {
            $form.find('[data-valmsg-for="Organisation"]').text("Please enter your organisation name.");
            isValid = false;
        } else if (organisation.length < 2 || organisation.length > 200) {
            $form.find('[data-valmsg-for="Organisation"]').text("Organisation name must be between 2 and 200 characters.");
            isValid = false;
        } else if (!/^[a-zA-Z0-9][a-zA-Z0-9\s.&,'()/+-]*$/.test(organisation) || containsHtmlOrScript(organisation)) {
            $form.find('[data-valmsg-for="Organisation"]').text("Organisation name contains invalid characters.");
            isValid = false;
        }

        // Interest
        if ($form.find("#Interest").val() === "") {
            $form.find('[data-valmsg-for="Interest"]').text("Please select an area of interest.");
            isValid = false;
        }

        // Email
        let email = $form.find("#Email").val().trim();
        const emailRegex = /^[a-zA-Z0-9._%+-]{2,}@(?:[a-zA-Z0-9-]{2,}\.)+[a-zA-Z]{2,}$/;

        if (email === "") {
            $form.find('[data-valmsg-for="Email"]')
                .text("Please enter your email address.");
            isValid = false;
        }
        else if (!emailRegex.test(email) || email.length > 150 || containsHtmlOrScript(email)) {
            $form.find('[data-valmsg-for="Email"]')
                .text("Please enter a valid email address (e.g. name@company.com).");
            isValid = false;
        }

        // Phone
        let phone = $form.find("#Phone").val().trim();
        if (phone !== "") {
            let cleanPhone = phone.replace(/[\s()-]/g, "");
            const phoneRegex = /^\+?[1-9]\d{6,14}$/;

            if (!phoneRegex.test(cleanPhone) || phone.length > 20 || containsHtmlOrScript(phone)) {
                $form.find('[data-valmsg-for="Phone"]').text("Please enter a valid contact number.");
                isValid = false;
            }
        }

        // Message - reject HTML/scripts even though optional
        let message = $form.find("#Message").val().trim();
        if (message !== "") {
            if (message.length > 1000) {
                $form.find('[data-valmsg-for="Message"]').text("Message cannot exceed 1000 characters.");
                isValid = false;
            } else if (containsHtmlOrScript(message)) {
                $form.find('[data-valmsg-for="Message"]').text("HTML or scripts are not allowed in the message.");
                isValid = false;
            }
        }

        var recaptchaResponse = getHomeCaptchaResponse();
        if (!recaptchaResponse) {
            $("#captchaError").text("Please complete the captcha.");
            isValid = false;
        }

        return isValid;
    }

    function getHomeCaptchaWidgetId() {
        var widgetId = $("#homeRecaptcha").attr("data-widget-id");
        return widgetId === undefined || widgetId === "" ? null : Number(widgetId);
    }

    function getHomeCaptchaResponse() {
        if (typeof grecaptcha === "undefined")
            return "";

        var widgetId = getHomeCaptchaWidgetId();
        return widgetId === null ? grecaptcha.getResponse() : grecaptcha.getResponse(widgetId);
    }

    function resetHomeCaptcha() {
        if (typeof grecaptcha === "undefined")
            return;

        var widgetId = getHomeCaptchaWidgetId();
        if (widgetId === null)
            grecaptcha.reset();
        else
            grecaptcha.reset(widgetId);
    }

});
