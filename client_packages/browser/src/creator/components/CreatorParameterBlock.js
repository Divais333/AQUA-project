const CreatorParameterBlock = {
    template: `
        <div @click="onClick()" class="creator_panel-items-block">
            <div class="creator_panel-items-block__title"> 
                {{ phrases('cef.customization.options.' + data.name) }}
            </div>

            <div v-if="data.type === 'select'" class="creator__control-select">
                <div @click="onClick_select('left')" class="creator__control-select_btn">
                    <span v-html="config.svg['arrow-switch']"><span>
                </div>
                <div class="creator__control-select_value">{{ getValue() }}</div>
                <div @click="onClick_select('right')" class="creator__control-select_btn">
                    <span class="rotate" v-html="config.svg['arrow-switch']"><span>
                </div>
            </div>

            <div v-if="data.type === 'button'" class="creator__control-select button">
                <div class="creator__control-select_value">{{ getValue() }}</div>
                <div @click="onClick_button()" class="creator__control-select_btn">
                    <span class="rotate" v-html="config.svg['arrow-switch']"><span>
                </div>
            </div>

            <div v-if="data.type === 'range'" class="creator__control-range">
                <span v-if="data.genderIcons" class="gender__icon" v-html="config.svg['female-icon']"></span>
                <div class="creator__control-range__slider">
                    <vue-range-slider height="3" speed="0" dotSize="11" :step="data.step" :min="data.min" :max="data.max" tooltip="none" :value="character[data.name]" @input="val => update(val)"></vue-range-slider>
                </div>
                <span v-if="data.genderIcons" class="gender__icon" v-html="config.svg['male-icon']"></span>
                <p>{{ (character[data.name] * 100).toFixed() }}%</p>
            </div>

            <div v-if="data.type === 'color-select'" class="creator__control-color">
                <div @click="onClick_select('left')" class="creator__control-select_btn">
                    <span v-html="config.svg['arrow-switch']"><span>
                </div>
                <div ref="colorView" class="creator__control-colors">
                    <div @click="update(item)" @wheel="scrollColor" v-for="(item, index) in getColors()" :class="{ current: currentIndex == item }" class="creator__control-colors__block" :style="{ background: item }"></div>
                </div>
                <div @click="onClick_select('right')" class="creator__control-select_btn">
                    <span class="rotate" v-html="config.svg['arrow-switch']"><span>
                </div>
            </div>
        </div>
    `,

    emits: ["update", "open:modal"],
    props: ["data", "character", "index", "phrases"],

    data() {
        return {
            config: customizationConfig,
        }
    },

    computed: {
        currentIndex() {
            return this.character[this.data.name]
        },
    },

    watch: {
        currentIndex() {
            if (this.data.type !== 'color-select') return;

            this.$nextTick(() => {
                this.$refs.colorView
                .querySelector('.current')
                .scrollIntoView({
                    behavior: 'auto',
                    block: 'nearest',
                })
            })
        },
    },

    methods: {
        getValue() {
            const value = this.character[this.data.name];
            if (typeof(this.character[this.data.name]) != 'undefined' && typeof(this.config.pictureLabels[this.data.name]) == 'undefined' && this.data.type != 'button') {
                if (this.data.hasOwnProperty("axisInput")) {
                    return "test";
                }
                else if (this.data.hasOwnProperty("showValue") && this.data.showValue == true) {
                    if (value < 0)
                        return this.phrases("cef.customization.optionValues.nothing");
                    else
                        return value;
                }
                else {
                    return this.phrases('cef.customization.optionValues.' + this.data.name + '.' + value);
                }
            }
            else {
                if (typeof(this.config.pictureLabels[this.data.name]) != 'undefined') {
                    return this.config.pictureLabels[this.data.name][value]
                }
                else {
                    return this.phrases('cef.customization.choose-option');
                }
            }
        },

        onClick() {
            switch(this.data.type) {
                case "button":
                    this.onClick_button();
                    return;
            }
        },

        getColors() {
            return this.data.values;
        },

        onClick_select(type) {
            let index = this.data.values.indexOf(this.character[this.data.name]);
            if (type == 'left') {
                if (index === 0) return;
                this.update(this.data.values[index - 1]);
            }
            
            if (type == 'right') {
                if (index >= this.data.values.length - 1) return;
                this.update(this.data.values[index + 1]);
            }
        },

        onClick_button() {
            this.$emit("open:modal", this.data.name);
        },

        scrollColor(event) {
            event.deltaY > 0 ? this.onClick_select('right') : this.onClick_select('left')
            event.stopPropagation()
            event.preventDefault()
        },

        update(val) {
            this.$emit("update", this.data.name, val);
        }
    }
}