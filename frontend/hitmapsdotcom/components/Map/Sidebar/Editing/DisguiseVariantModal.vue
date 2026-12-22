<template>
    <modal :modal-title="title"
           id="disguise-variant-modal"
           ref="innerModal"
           tabindex="-1"
           role="dialog">
        <div v-if="mode === 'replace'" class="alert alert-warning">
            {{ $t('map.replace-scenario-warning') }}
        </div>
        <div class="form-group" v-if="mode !== 'replace'">
            <label for="scenario-name">{{ $t('map.scenario-name') }}</label>
            <input id="scenario-name"
                   name="scenario-name"
                   class="form-control"
                   v-model="name"
                   maxlength="255"
                   required>
        </div>
        <div class="form-group" v-if="mode !== 'rename'">
            <label for="scenario-source">{{ $t('map.copy-from-scenario') }}</label>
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
            <game-button type="button" @click="submit">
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
            sourceVariantId: null
        }
    },
    computed: {
        title() {
            if (this.mode === 'rename') {
                return this.$t('map.rename-scenario');
            }
            if (this.mode === 'replace') {
                return this.$t('map.replace-scenario-areas');
            }
            return this.$t('map.new-scenario');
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
                        label: this.mode === 'create' ? variant.name : `${disguiseName} — ${variant.name}`
                    });
                });
            });
            return options.sort((a, b) => a.label.localeCompare(b.label));
        }
    },
    methods: {
        showCreate() {
            this.mode = 'create';
            this.name = '';
            this.sourceVariantId = this.currentDisguiseVariant ? this.currentDisguiseVariant.id : (this.sourceOptions[0] && this.sourceOptions[0].id);
            this.$refs.innerModal.showModal();
        },
        showRename() {
            this.mode = 'rename';
            this.name = this.currentDisguiseVariant ? this.currentDisguiseVariant.name : '';
            this.$refs.innerModal.showModal();
        },
        showReplace() {
            this.mode = 'replace';
            this.sourceVariantId = this.sourceOptions[0] ? this.sourceOptions[0].id : null;
            this.$refs.innerModal.showModal();
        },
        deleteCurrent() {
            if (!this.currentDisguiseVariant) {
                return;
            }
            if (!window.confirm(this.$t('map.delete-scenario-warning'))) {
                return;
            }
            useAuthenticatedFetch(`${this.apiDomain}/api/disguise-variants/${this.currentDisguiseVariant.id}`, {
                method: 'DELETE'
            }).then(() => {
                this.$emit('deleted', this.currentDisguiseVariant.id);
                this.$toastr.s('Scenario deleted.');
            }).catch(err => {
                console.error(err);
                this.$toastr.e('Failed to delete the scenario.');
            });
        },
        submit() {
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
                this.$emit('created', resp.data);
                this.$toastr.s('Scenario created.');
                this.hideModal();
            }).catch(err => {
                console.error(err);
                this.$toastr.e(this.errorMessage(err, 'Failed to create the scenario.'));
            });
        },
        renameVariant() {
            useAuthenticatedFetch(`${this.apiDomain}/api/disguise-variants/${this.currentDisguiseVariant.id}`, {
                method: 'PATCH',
                body: { name: this.name }
            }).then(resp => {
                this.$emit('renamed', resp.data);
                this.$toastr.s('Scenario renamed.');
                this.hideModal();
            }).catch(err => {
                console.error(err);
                this.$toastr.e(this.errorMessage(err, 'Failed to rename the scenario.'));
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
                this.$emit('replaced', resp.data);
                this.$toastr.s('Scenario areas replaced.');
                this.hideModal();
            }).catch(err => {
                console.error(err);
                this.$toastr.e(this.errorMessage(err, 'Failed to replace the scenario areas.'));
            });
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
