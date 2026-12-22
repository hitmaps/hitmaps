<template>
    <div class="disguise-trespassing-menu">
        <p class="delete-help">
            <icon name="fa6-solid:trash"/>
            {{ $t('map.delete-existing-region') }}
        </p>
        <p>{{ $t('map.select-disguise-for-editing') }}</p>
        <div class="search-box">
            <select ref="disguisePicker"
                    name="disguise-menu-dropdown"
                    class="form-select control-button"
                    @change="changeDisguise"
                    data-style="control-button">
                <option value="NONE">None</option>
                <option v-for="disguise in disguises"
                        :key="disguise.id"
                        :value="disguise.id">
                    {{ disguise.suit ? $t('map.suit-disguise', { suitName: disguise.name }) : disguise.name }}
                </option>
            </select>
        </div>
        <template v-if="currentDisguise !== null">
            <section class="menu-group variant-group">
                <h4 id="variant-heading" class="group-label">{{ $t('map.variant-section') }}</h4>
                <p v-if="sortedVariants.length === 1" class="current-name">{{ sortedVariants[0].name }}</p>
                <div v-else-if="sortedVariants.length > 1" class="search-box">
                    <label class="visually-hidden" for="editor-scenario">{{ $t('map.variant') }}</label>
                    <select id="editor-scenario"
                            class="form-select control-button"
                            aria-labelledby="variant-heading"
                            :value="currentDisguiseVariant ? currentDisguiseVariant.id : ''"
                            @change="changeVariant">
                        <option v-for="variant in sortedVariants" :key="variant.id" :value="variant.id">
                            {{ variant.name }}
                        </option>
                    </select>
                </div>
                <div class="editor-button variant-action" @click="openCreate">
                    <h3>
                        <icon name="fa6-solid:circle-plus"/>
                        {{ $t('map.new-variant') }}
                    </h3>
                    <p>{{ $t('map.create-variant-help') }}</p>
                </div>
                <div v-if="canReplaceAreas" class="editor-button variant-action" @click="openReplace">
                    <h3>
                        <icon name="fa6-solid:copy"/>
                        {{ $t('map.replace-variant-areas') }}
                    </h3>
                    <p>{{ $t('map.replace-variant-help') }}</p>
                </div>
                <div v-if="currentDisguiseVariant" class="editor-button variant-action" @click="openRename">
                    <h3>
                        <icon name="fa6-solid:pencil"/>
                        {{ $t('map.rename-variant') }}
                    </h3>
                </div>
                <div v-if="sortedVariants.length > 1" class="editor-button variant-action" @click="deleteScenario">
                    <h3>
                        <icon name="fa6-solid:trash"/>
                        {{ $t('map.delete-variant') }}
                    </h3>
                </div>
            </section>
            <section class="menu-group region-group">
                <h4 class="group-label">{{ $t('map.region-section') }}</h4>
                <div class="editor-button region-trespassing"
                     :class="drawingActive && drawingType === 'trespassing' ? 'selected' : ''"
                     @click="initDraw('trespassing')">
                    <h3>
                        <icon name="fa6-solid:circle-plus"/>
                        {{ $t('map.add-trespassing-region') }}
                    </h3>
                    <p>{{ $t('map.toggle-trespassing-builder') }}</p>
                </div>
                <div class="editor-button region-hostile"
                     :class="drawingActive && drawingType === 'hostile' ? 'selected' : ''"
                     @click="initDraw('hostile')">
                    <h3>
                        <icon name="fa6-solid:circle-plus"/>
                        {{ $t('map.add-hostile-region') }}
                    </h3>
                    <p>{{ $t('map.toggle-hostile-builder') }}</p>
                </div>
            </section>
        </template>
        <div v-else class="editor-button" @click="initCopyDisguiseModal">
            <h3>
                <icon name="fa6-solid:copy"/>
                {{ $t('map.copy-regions') }}
            </h3>
            <p>{{ $t('map.click-to-copy-regions') }}</p>
        </div>
        <div class="editor-button close-menu"
             @click="$emit('launch-editor', 'MENU')">
            <h3>
                <icon name="fa6-solid:circle-xmark"/>
                {{ $t('map.close-disguise-menu') }}
            </h3>
        </div>
        <copy-disguise-regions ref="copyDisguiseModal" :disguises="disguises" @disguises-copied="onDisguisesCopied" />
        <disguise-variant-modal ref="variantModal"
                                :disguises="disguises"
                                :current-disguise="currentDisguise"
                                :current-disguise-variant="currentDisguiseVariant"
                                @created="onVariantCreated"
                                @renamed="onVariantRenamed"
                                @replaced="onVariantReplaced"
                                @deleted="onVariantDeleted" />
    </div>
</template>

<script>
export default {
    name: "EditDisguiseRegions",
    props: {
        disguises: Array,
        drawingActive: Boolean,
        currentDisguise: Object,
        currentDisguiseVariant: Object
    },
    computed: {
        sortedVariants() {
            if (!this.currentDisguise || !this.currentDisguise.variants) {
                return [];
            }
            return [...this.currentDisguise.variants].sort((a, b) => a.order - b.order || a.id - b.id);
        },
        canReplaceAreas() {
            if (!this.currentDisguiseVariant) {
                return false;
            }
            return (this.disguises || []).some(disguise =>
                (disguise.variants || []).some(variant => variant.id !== this.currentDisguiseVariant.id));
        }
    },
    data() {
        return {
            drawingType: null
        }
    },
    mounted() {
        if (this.currentDisguise) {
            this.$refs.disguisePicker.value = this.currentDisguise.id;
        }
    },
    methods: {
        changeDisguise(e) {
            if (e.target.value === 'NONE') {
                this.$emit('disguise-selected', 'NONE');
                return;
            }

            this.$emit('disguise-selected', this.disguises.find(x => x.id === parseInt(e.target.value, 10)));
        },
        initDraw(type) {
            this.drawingType = type;
            this.$emit('enable-region-creation', type);
        },
        initCopyDisguiseModal() {
            this.$refs.copyDisguiseModal.showModal();
        },
        changeVariant(event) {
            const variant = this.sortedVariants.find(item => item.id === parseInt(event.target.value, 10));
            if (variant) {
                this.$emit('disguise-variant-selected', variant);
            }
        },
        openCreate() {
            this.$refs.variantModal.showCreate();
        },
        openReplace() {
            this.$refs.variantModal.showReplace();
        },
        openRename() {
            this.$refs.variantModal.showRename();
        },
        deleteScenario() {
            this.$refs.variantModal.deleteCurrent();
        },
        onDisguisesCopied(result) {
            this.$emit('disguises-copied', result);
        },
        onVariantCreated(variant) {
            this.$emit('variant-created', variant);
        },
        onVariantRenamed(variant) {
            this.$emit('variant-renamed', variant);
        },
        onVariantReplaced(areas) {
            this.$emit('replace-variant-areas', areas);
        },
        onVariantDeleted(variantId) {
            this.$emit('variant-deleted', variantId);
        }
    },
    watch: {
        currentDisguise() {
            this.$nextTick(_ => this.$refs.disguisePicker.value = this.currentDisguise === null ? 'NONE' : this.currentDisguise.id);
        }
    }
}
</script>

<style lang="scss" scoped>
.disguise-trespassing-menu {
    &:deep(.control-button) {
        border-radius: 3px;
        background-color: rgba(22, 24, 29, 0.75);
        color: #fff;
        box-shadow: none;
        border: solid 2px #2a2d31;
        opacity: 0.85;
        width: 100%;
        margin-bottom: 10px;

        &:hover {
            opacity: 1;
            border-color: #fff;
        }
    }

    &:deep(.bootstrap-select) {
        width: 368px !important;

        > .dropdown-toggle {
            &.bs-placeholder {
                color: #fff;

                &:hover,
                &:active,
                &:focus {
                    color: #fff;
                }
            }
        }

        .dropdown-header {
            background: #eee;
            text-transform: uppercase;
        }
    }

    h2 {
        color: #fff;
        text-transform: uppercase;
    }

    h3 {
        color: #fff;
    }

    p {
        color: #fff;
    }

    .editor-button {
        border-radius: 3px;
        background: rgba(22, 24, 29, 0.75);
        color: #fff;
        box-shadow: none;
        border: solid 2px #2a2d31;
        opacity: 0.85;
        margin-bottom: 10px;
        width: 100%;
        padding: 20px;
        text-align: left;

        h3 {
            font-size: 1.25rem;
        }

        &:hover,
        &.selected {
            cursor: pointer;
            opacity: 1;
            border-color: #fff;
        }

        &.variant-action {
            box-shadow: inset 5px 0 0 #c5cad3;
        }

        &.region-trespassing {
            box-shadow: inset 5px 0 0 #ffe14a;
        }

        &.region-hostile {
            box-shadow: inset 5px 0 0 #ff3b30;
        }

        &.close-menu {
            padding: 12px 16px;
            text-align: center;
            background: transparent;
            border-color: #fb0111;
            margin-top: 18px;
            opacity: 1;

            h3 {
                font-size: 1.05rem;
                margin: 0;
            }

            &:hover {
                background: #fb0111;
                border-color: #fb0111;
            }
        }
    }

    .menu-group {
        margin: 16px 0 8px;
        padding: 12px 12px 4px;
        border: 1px solid #3a3e44;
        border-radius: 6px;

        .group-label {
            margin: 0 2px 10px;
            font-size: 0.72rem;
            font-weight: 700;
            letter-spacing: 0.12em;
            text-transform: uppercase;
            color: #aeb4be;
        }

        .current-name {
            margin: -2px 2px 12px;
            font-size: 1.05rem;
            font-weight: 600;
        }

        .editor-button {
            padding: 12px 14px 12px 18px;
            opacity: 1;

            h3 {
                margin-bottom: 0.25rem;
            }

            p {
                margin-bottom: 0;
            }
        }
    }

    .variant-group {
        border-color: #6d7380;
    }

    .region-group {
        border-color: #6a5a32;
    }
}
</style>