var auth = new Vue({
    el: "#auth",
    data: {
        opened: false,

        page: "login",

        regData: {
            login: "",
            email: "",
            password: "",
            confirmPassword: "",
            promocode: ""
        },

        loginData: {
            login: "",
            password: ""
        },

        recoveryData: {
            email: "",
            isCodeSended: false,
            code: "",
        }
    },

    methods: {
        setPage(page) {
            this.page = page;
        },

        open(login) {
            this.page = login == null || login == '' ? "register" : "login";
            this.opened = true;
            this.loginData.login = login;
        },

        reset() {
            this.opened = false;
        },

        onRegister() {
            RAGE.Client("client:OnSignUpv2", this.regData.login, this.regData.email, "", this.regData.password, this.regData.confirmPassword);
        },

        onLogin() {
            RAGE.Client("client:OnSignInv2", this.loginData.login, this.loginData.password);
        },

        setRestoreStep(step) {
            if (step == 1)
                this.recoveryData.isCodeSended = true;
        },

        onRestore() {
            RAGE.Server("restorepass", this.recoveryData.isCodeSended ? 1 : 0,
                this.recoveryData.isCodeSended ? this.recoveryData.code : this.recoveryData.email)
        }
    }
});