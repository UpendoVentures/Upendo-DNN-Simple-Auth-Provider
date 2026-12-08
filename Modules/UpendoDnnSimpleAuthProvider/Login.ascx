<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="Login.ascx.cs" Inherits="UpendoVentures.Auth.UpendoDnnSimpleAuthProvider.Login" %>
<%@ Import Namespace="DotNetNuke.Common.Utilities" %>
<%@ Register TagPrefix="dnn" Assembly="DotNetNuke" Namespace="DotNetNuke.UI.WebControls" %>
<%@ Register TagPrefix="dnn" Namespace="DotNetNuke.Web.UI.WebControls.Internal" Assembly="DotNetNuke.Web" %>

<div class="uvsa dnnLoginService dnnClear" data-uvsa-root="true">

    <p id="LoginHeader" class="uvsa-intro" runat="server"></p>

    <asp:Panel ID="pnlRequestCode" runat="server" CssClass="uvsa-step" DefaultButton="btnSendEmail">
        <div class="uvsa-field">
            <asp:Label ID="plUsername" AssociatedControlID="txtUsername" runat="server" CssClass="uvsa-label form-label" />
            <asp:TextBox ID="txtUsername" runat="server" CssClass="uvsa-input form-control" ValidationGroup="Upendo" ClientIDMode="Static"
                autocomplete="username" autocapitalize="none" autocorrect="off" spellcheck="false" aria-required="true" aria-describedby="rfvTxtUsername" />
            <asp:RequiredFieldValidator
                ID="rfvTxtUsername"
                runat="server"
                ClientIDMode="Static"
                ControlToValidate="txtUsername"
                ValidationGroup="Upendo"
                Display="Dynamic"
                SetFocusOnError="true"
                CssClass="uvsa-error" />
        </div>

        <div id="msgCounter" class="uvsa-status alert alert-info" role="status" aria-live="polite" hidden>
            <span id="valueNotifyMessageSpan" runat="server" clientidmode="Static"></span>
            <span class="uvsa-countdown" aria-live="off"><strong><span id="valueTimeSpan" runat="server" clientidmode="Static"></span></strong><span id="valueMessageSpan" runat="server" clientidmode="Static"></span></span>
            <span id="valueTryMessageSpan" runat="server" clientidmode="Static"></span>
        </div>

        <div id="dnnFormItemSendButton" class="uvsa-actions">
            <asp:Button ID="btnSendEmail" runat="server" resourcekey="SendCode" Text="Send Code" CssClass="uvsa-btn btn btn-outline-primary" OnClick="btnSendEmail_Click" ValidationGroup="Upendo" ClientIDMode="Static" />
        </div>
    </asp:Panel>

    <asp:Panel ID="pnlVerifyCode" runat="server" CssClass="uvsa-step" DefaultButton="cmdLogin">
        <div class="uvsa-field">
            <asp:Label ID="plPassword" AssociatedControlID="txtPassword" runat="server" resourcekey="Passwords" CssClass="uvsa-label form-label" ViewStateMode="Disabled"><span id="valueVerificationCodeMessageSpan" runat="server"></span></asp:Label>
            <asp:TextBox ID="txtPassword" runat="server" CssClass="uvsa-input uvsa-code form-control" ValidationGroup="Upendo" ClientIDMode="Static" MaxLength="128"
                autocomplete="one-time-code" autocapitalize="none" autocorrect="off" spellcheck="false" inputmode="text" aria-describedby="msgCounter" />
        </div>

        <div class="uvsa-field" id="divCaptcha1" runat="server" visible="false">
            <asp:Label ID="plCaptcha" AssociatedControlID="ctlCaptcha" runat="server" resourcekey="Captcha" CssClass="uvsa-label form-label" />
        </div>
        <div class="uvsa-field uvsa-captcha dnnCaptcha" id="divCaptcha2" runat="server" visible="false">
            <dnn:captchacontrol id="ctlCaptcha" captchawidth="130" captchaheight="40" runat="server" errorstyle-cssclass="uvsa-error dnnCaptcha" viewstatemode="Disabled" validationgroup="Upendo" />
        </div>

        <div class="uvsa-field uvsa-check" hidden>
            <asp:Label ID="lblLoginRememberMe" runat="server" CssClass="uvsa-label" />
            <span class="dnnLoginRememberMe form-check">
                <asp:CheckBox ID="chkCookie" resourcekey="Remember" runat="server" /></span>
        </div>

        <div class="uvsa-actions">
            <asp:Label ID="lblLogin" runat="server" AssociatedControlID="cmdLogin" CssClass="uvsa-help" ViewStateMode="Disabled" />
            <asp:Button ID="cmdLogin" resourcekey="cmdLogin" Text="Login" CssClass="uvsa-btn btn btn-primary" runat="server" CausesValidation="true" ValidationGroup="Upendo" />
            <asp:HyperLink ID="cancelLink" runat="server" CssClass="uvsa-btn uvsa-link btn btn-link" resourcekey="cmdCancel" />
        </div>
    </asp:Panel>

    <div class="uvsa-links dnnLoginActions" hidden>
        <ul class="dnnActions">
            <li id="liRegister" runat="server">
                <asp:HyperLink ID="registerLink" runat="server" CssClass="uvsa-link" resourcekey="cmdRegister" ViewStateMode="Disabled" /></li>
            <li id="liPassword" runat="server">
                <asp:HyperLink ID="passwordLink" runat="server" CssClass="uvsa-link" resourcekey="cmdPassword" ViewStateMode="Disabled" /></li>
        </ul>
    </div>
</div>

<dnn:dnnscriptblock runat="server">
    <script type="text/javascript">
        /* Upendo DNN Simple Authentication Provider: login behavior. No jQuery or MS AJAX dependency. */
        (function () {
            'use strict';

            var root = document.querySelector('[data-uvsa-root]');
            if (!root || root.getAttribute('data-uvsa-ready') === 'true') {
                return;
            }
            root.setAttribute('data-uvsa-ready', 'true');

            var MIN_USERNAME_LENGTH = 3;
            var username = document.getElementById('txtUsername');
            var sendButton = document.getElementById('btnSendEmail');
            var status = document.getElementById('msgCounter');
            var timeElement = document.getElementById('valueTimeSpan');
            var remainingSeconds = 0;
            var showHours = false;

            function setDisabled(button, disabled) {
                if (!button) {
                    return;
                }
                button.setAttribute('aria-disabled', disabled ? 'true' : 'false');
                button.classList.toggle('disabled', disabled);
            }

            function updateSendButton() {
                var hasUsername = !!username && username.value.trim().length >= MIN_USERNAME_LENGTH;
                setDisabled(sendButton, !hasUsername || remainingSeconds > 0);
            }

            function parseSeconds(text) {
                if (!text) {
                    return NaN;
                }
                text = text.trim();
                if (/^\d+$/.test(text)) {
                    return parseInt(text, 10);
                }
                var parts = text.split(':').map(function (part) { return parseInt(part, 10); });
                if (parts.length === 3 && parts.every(isFinite)) {
                    return (parts[0] * 3600) + (parts[1] * 60) + parts[2];
                }
                return NaN;
            }

            function pad(value) {
                return value < 10 ? '0' + value : String(value);
            }

            function formatSeconds(seconds) {
                if (seconds >= 3600 || showHours) {
                    return pad(Math.floor(seconds / 3600)) + ':' + pad(Math.floor((seconds % 3600) / 60)) + ':' + pad(seconds % 60);
                }
                return String(seconds);
            }

            function tick() {
                if (remainingSeconds <= 0) {
                    remainingSeconds = 0;
                    if (status) {
                        status.hidden = true;
                    }
                    updateSendButton();
                    return;
                }
                timeElement.textContent = formatSeconds(remainingSeconds);
                timeElement.setAttribute('data-remaining-seconds', String(remainingSeconds));
                remainingSeconds--;
                window.setTimeout(tick, 1000);
            }

            if (timeElement) {
                var serverSeconds = parseInt(timeElement.getAttribute('data-remaining-seconds'), 10);
                var displayed = timeElement.textContent || '';
                showHours = displayed.indexOf(':') !== -1;
                remainingSeconds = isFinite(serverSeconds) ? serverSeconds : parseSeconds(displayed);
                if (!isFinite(remainingSeconds) || remainingSeconds < 0) {
                    remainingSeconds = 0;
                }
                if (remainingSeconds > 0 && status) {
                    status.hidden = false;
                    tick();
                }
            }

            if (username) {
                username.addEventListener('input', updateSendButton);
                username.addEventListener('change', updateSendButton);
            }

            if (sendButton) {
                sendButton.addEventListener('click', function (event) {
                    if (sendButton.getAttribute('aria-disabled') === 'true') {
                        event.preventDefault();
                        event.stopImmediatePropagation();
                        if (username && username.value.trim().length < MIN_USERNAME_LENGTH) {
                            username.focus();
                        }
                    }
                }, true);
            }

            /* Prevent duplicate submissions once a valid postback from this form has started. */
            document.addEventListener('submit', function (event) {
                var submitter = event.submitter || document.activeElement;
                if (event.defaultPrevented || !submitter || !root.contains(submitter)) {
                    return;
                }
                if (root.getAttribute('data-uvsa-busy') === 'true') {
                    event.preventDefault();
                    return;
                }
                root.setAttribute('data-uvsa-busy', 'true');
                submitter.setAttribute('aria-busy', 'true');
                window.setTimeout(function () {
                    Array.prototype.forEach.call(root.querySelectorAll('input.uvsa-btn, button.uvsa-btn'), function (button) {
                        setDisabled(button, true);
                    });
                }, 0);
            });

            /* Reset the busy state when the page is restored from the back/forward cache. */
            window.addEventListener('pageshow', function (event) {
                if (!event.persisted) {
                    return;
                }
                root.removeAttribute('data-uvsa-busy');
                Array.prototype.forEach.call(root.querySelectorAll('.uvsa-btn'), function (button) {
                    button.removeAttribute('aria-busy');
                    setDisabled(button, false);
                });
                updateSendButton();
            });

            updateSendButton();
            /* Password managers can fill the field after load without firing input events. */
            window.setTimeout(updateSendButton, 500);
        }());
    </script>
</dnn:dnnscriptblock>
