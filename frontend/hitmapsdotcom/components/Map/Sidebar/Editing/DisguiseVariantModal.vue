<template>
    <modal :modal-title="title"
           id="disguise-variant-modal"
           ref="innerModal"
           tabindex="-1"
           role="dialog">
        <i18n-t v-if="mode === 'delete'" keypath="map.delete-variant-warning" tag="p">
            <template #variantName><strong>{{ variantLabel(currentDisguiseVariant && currentDisguiseVariant.name) }}</strong></template>
        </i18n-t>
        <div v-if="mode === 'replace'" class="alert alert-warning">
            {{ $t('map.replace-variant-warning') }}
        </div>
        <div class="form-group" v-if="mode !== 'replace' && mode !== 'delete'">
            <label for="scenario-name">{{ $t('map.variant-name') }}</label>
            <input id="scenario-name"
                   name="scenario-name"
                   class="form-control"
                   v-model="name"
                   maxlength="255"
                   required>
        </div>
        <div class="form-group" v-if="mode !== 'rename' && mode !== 'delete'">
            <label for="scenario-source">{{ $t('map.copy-from-variant') }}</label>
            <select id="scenario-source"
                    name="scenario-source"
                    class="form-select"
                    v-model="sourceVariantId"
                    required>
                <option v-for="option in sourceOptions" :key="option.id" :value="option.id">
                    {{ option.label }}
                </option>
            </select>
        </div>
        <template v-slot:modal-footer>
            <game-button type="button" @click="hideModal">
                <game-icon icon="failed" font-style="normal" />
                {{ $t('form.cancel') }}
            </game-button>
            <span v-if="mode === 'delete'" class="delete">
                <game-button type="button" @click="confirmDelete" :disabled="saving">
                    <game-icon icon="arrow-right" font-style="normal" />
                    {{ $t('map.delete') }}
                </game-button>
            </span>
            <game-button v-else type="button" @click="submit" :disabled="saving">
                <game-icon icon="check" font-style="normal" />
                {{ mode === 'replace' ? $t('form.copy') : $t('form.save') }}
            </game-button>
        </template>
    </modal>
</template>

<script>
import Modal from "../../../Modal.vue";
import GameButton from "../../../GameButton.vue";
import GameIcon from "../../../GameIcon.vue";

export default {
    name: "DisguiseVariantModal",
    components: {GameIcon, GameButton, Modal},
    props: {
        disguises: Array,
        currentDisguise: Object,
        currentDisguiseVariant: Object
    },
    setup() {
        const config = useRuntimeConfig();
        return {
            apiDomain: config.public.apiDomain
        };
    },
    data() {
        return {
            mode: 'create',
            name: '',
            sourceVariantId: null,
            saving: false
        }
    },
    computed: {
        title() {
            if (this.mode === 'rename') {
                return this.$t('map.rename-variant');
            }
            if (this.mode === 'replace') {
                return this.$t('map.replace-variant-areas');
            }
            if (this.mode === 'delete') {
                return this.$t('map.delete-variant');
            }
            return this.$t('map.new-variant');
        },
        sourceOptions() {
            const options = [];
            const disguises = this.mode === 'create'
                ? [this.currentDisguise].filter(Boolean)
                : (this.disguises || []);
            disguises.forEach(disguise => {
                const disguiseName = disguise.suit
                    ? this.$t('map.suit-disguise', { suitName: disguise.name })
                    : disguise.name;
                (disguise.variants || []).forEach(variant => {
                    if (this.mode === 'replace' && this.currentDisguiseVariant && variant.id === this.currentDisguiseVariant.id) {
                        return;
                    }
                    options.push({
                        id: variant.id,
                        label: this.mode === 'create' ? this.variantLabel(variant.name) : `${disguiseName} — ${this.variantLabel(variant.name)}`
                    });
                });
            });
            return options.sort((a, b) => a.label.localeCompare(b.label));
        }
    },
    methods: {
        showCreate() {
            if (this.saving) {
                return;
            }
            this.mode = 'create';
            this.saving = false;
            this.name = '';
            this.sourceVariantId = this.currentDisguiseVariant ? this.currentDisguiseVariant.id : (this.sourceOptions[0] && this.sourceOptions[0].id);
            this.$refs.innerModal.showModal();
        },
        showRename() {
            if (this.saving) {
                return;
            }
            this.mode = 'rename';
            this.saving = false;
            this.name = this.currentDisguiseVariant ? this.variantLabel(this.currentDisguiseVariant.name) : '';
            this.$refs.innerModal.showModal();
        },
        showReplace() {
            if (this.saving) {
                return;
            }
            this.mode = 'replace';
            this.saving = false;
            this.sourceVariantId = this.sourceOptions[0] ? this.sourceOptions[0].id : null;
            this.$refs.innerModal.showModal();
        },
        deleteCurrent() {
            if (this.saving || !this.currentDisguiseVariant || this.isDefaultVariant(this.currentDisguiseVariant)) {
                return;
            }
            this.mode = 'delete';
            this.saving = false;
            this.$refs.innerModal.showModal();
        },
        confirmDelete() {
            if (this.saving || !this.currentDisguiseVariant || this.isDefaultVariant(this.currentDisguiseVariant)) {
                return;
            }
            this.saving = true;
            const variantId = this.currentDisguiseVariant.id;
            useAuthenticatedFetch(`${this.apiDomain}/api/disguise-variants/${variantId}`, {
                method: 'DELETE'
            }).then(() => {
                this.saving = false;
                this.$emit('deleted', variantId);
                this.$toastr.s('Variant deleted.');
                this.hideModal();
            }).catch(err => {
                this.saving = false;
                console.error(err);
                this.$toastr.e(this.errorMessage(err, 'Failed to delete the variant.'));
            });
        },
        submit() {
            if (this.saving) {
                return;
            }
            this.saving = true;
            if (this.mode === 'create') {
                this.createVariant();
            } else if (this.mode === 'rename') {
                this.renameVariant();
            } else {
                this.replaceAreas();
            }
        },
        createVariant() {
            useAuthenticatedFetch(`${this.apiDomain}/api/disguise-variants`, {
                method: 'POST',
                body: {
                    disguiseId: this.currentDisguise.id,
                    name: this.name,
                    sourceVariantId: this.sourceVariantId
                }
            }).then(resp => {
                this.saving = false;
                this.$emit('created', resp.data);
                this.$toastr.s('Variant created.');
                this.hideModal();
            }).catch(err => {
                this.saving = false;
                console.error(err);
                this.$toastr.e(this.errorMessage(err, 'Failed to create the variant.'));
            });
        },
        renameVariant() {
            useAuthenticatedFetch(`${this.apiDomain}/api/disguise-variants/${this.currentDisguiseVariant.id}`, {
                method: 'PATCH',
                body: { name: this.name }
            }).then(resp => {
                this.saving = false;
                this.$emit('renamed', resp.data);
                this.$toastr.s('Variant renamed.');
                this.hideModal();
            }).catch(err => {
                this.saving = false;
                console.error(err);
                this.$toastr.e(this.errorMessage(err, 'Failed to rename the variant.'));
            });
        },
        replaceAreas() {
            useAuthenticatedFetch(`${this.apiDomain}/api/disguise-variants/replace-areas`, {
                method: 'POST',
                body: {
                    sourceVariantId: this.sourceVariantId,
                    targetVariantId: this.currentDisguiseVariant.id
                }
            }).then(resp => {
                this.saving = false;
                this.$emit('replaced', resp.data);
                this.$toastr.s('Variant areas replaced.');
                this.hideModal();
            }).catch(err => {
                this.saving = false;
                console.error(err);
                this.$toastr.e(this.errorMessage(err, 'Failed to replace the variant areas.'));
            });
        },
        variantLabel(name) {
            return name === 'Ambient' ? 'Default' : name;
        },
        isDefaultVariant(variant) {
            const variants = [...(this.currentDisguise && this.currentDisguise.variants || [])]
                .sort((a, b) => a.order - b.order || a.id - b.id);
            return variants.length > 0 && variants[0].id === variant.id;
        },
        errorMessage(err, fallback) {
            return err && err.data && err.data.message ? err.data.message : fallback;
        },
        hideModal() {
            this.$refs.innerModal.hideModal();
        }
    }
}
</script>

<style lang="scss" scoped>
.delete > button.game-button.btn-block:not(:disabled) {
    background: #dc3545;

    &:hover {
        background: #c82333;
    }
}
</style>
