const NavigatorCategory = {
    template: `
        <div class="category full-width category__player" :class="{ showed: cat == type }" :style="{ '--max-height': GetMinHeight() + 'rem' }">
            <div class="label row-block full-width justify-between align-center" @click="OnCat()">
                <div class="row-block">
                    <div :class="{ active: cat == type }" v-html="SVG[type]"></div>
                    <span class="label__text">{{ UMGetLanguage(type) }}</span>
                </div>
                <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 13.061 7.591" class="label__picture-arrow"><path d="M.53.53l6 6 6-6" fill="none"></path></svg>
            </div>
            <div class="list row-block full-width justify-between align-center">
                <div class="items-container full-width">
                    <div v-for="(item, index) in items" @click="OnPage(item)" class="list-item align-center row-block full-width" :class="{ selected: item == page }">
                        <div class="line vertical"></div>
                        <div class="line horizontal"></div>
                        <div class="text-container align-center full-width">{{ UMGetLanguage(item) }}</div>
                    </div>
                </div>
            </div>
        </div>
    `,
    data() {
        return {
            SVG: UserMenu_SVG,
            UMGetLanguage
        }
    },
    props: ["type", "items", "cat", "page"],
    methods: {
        OnCat() {
            UserMenu.SelectCategory(this.type);
        },
        OnPage(item) {
            UserMenu.SelectPage(item);
        },

        GetMinHeight() {
            return this.items.length == 0 ? 0 : (2.625 * this.items.length) + 1.5625;
        }
    }
};      