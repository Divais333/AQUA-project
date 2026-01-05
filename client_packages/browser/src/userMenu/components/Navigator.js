const Navigator = {
    template: `
        <nav>
            <div class="user-meta align-center row-block">
                <div class="user-meta__picture" style="background-image: url('http://a.rsg.sc/n/reverbtw');"></div>
                <div class="column-block">
                    <span class="user-meta__title">Логин</span>
                    <span class="user-meta__text">{{log}} <span class="user-meta__admin" v-if="adm != 0">{{adm}}</span></span>
                </div>
            </div>
            <div class="categories full-width column-block">
                <navigator-category v-for="(item, index) in Object.keys(categories)" :cat="ccat" :type="item" :items="categories[item]" :page="cpage"></navigator-category>
            </div>
        </nav>
    `,
    components: {
        NavigatorCategory,
    },
    props: ["categories", "ccat", "cpage", "log", "adm"],
}