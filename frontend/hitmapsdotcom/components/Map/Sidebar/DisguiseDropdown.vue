<template>
    <div class="search-box">
        <div class="card">
            <div class="card-header" id="header-disguises">
                <div class="name collapsed control-button"
                     ref="disguiseToggle"
                     data-bs-toggle="collapse"
                     data-bs-target="#body-disguises"
                     aria-expanded="false"
                     aria-controls="body-digsuies">
                    <icon name="fa6-regular:user"/>
                    <span class="disguise-text">
                        {{ currentDisguise === null ? $t('map.disguises') : disguiseLabel(currentDisguise) }}
                    </span>
                    <span class="carets">
                        <icon class="caret-down" name="fa6-solid:caret-down"/>
                        <icon class="caret-up" name="fa6-solid:caret-up"/>
                    </span>
                </div>
            </div>
            <div id="body-disguises"
                 class="collapse"
                 aria-labelledby="header-disguises">
                <div class="card-body disguises">
                    <div class="row">
                        <div class="col-12" @click="changeDisguise('NONE')">
                            <div class="disguise" style="background: #fff url('https://media.hitmaps.com/img/hitman3/ui/tiles/any_disguise.jpg') center center / auto no-repeat">
                                <p>{{ $t('map.none') }}</p>
                            </div>
                        </div>
                        <div @click="changeDisguise(disguise)"
                             v-for="disguise in disguises"
                             :key="disguise.id"
                             class="col-12">
                            <div class="disguise" :style="`background: url('${disguise.image}') center 70% / cover no-repeat`">
                                <i18n-t keypath="map.suit-disguise" tag="p" class="disguise-info" v-if="disguise.suit">
                                    <template v-slot:suitName>{{ disguise.name }}</template>
                                </i18n-t>
                                <p class="disguise-info" v-else>{{ disguise.name }}</p>
                                <div v-if="sortedVariants(disguise).length > 1" class="variant-row" @click.stop>
                                    <button v-for="variant in sortedVariants(disguise)"
                                            :key="variant.id"
                                            type="button"
                                            class="variant-choice"
                                            :class="{ active: isCurrentVariant(disguise, variant) }"
                                            @click="pickVariant(disguise, variant)">
                                        {{ variantLabel(variant.name) }}
                                    </button>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</template>

<script>
export default {
    name: "DisguiseDropdown",
    props: {
        game: Object,
        mission: Object,
        disguises: Array,
        currentDisguise: Object,
        currentDisguiseVariant: Object
    },
    data() {
        return {
            cachedDisguiseAreas: []
        }
    },
    methods: {
        variantLabel(name) {
            return name === 'Ambient' ? 'Default' : name;
        },
        sortedVariants(disguise) {
            return [...(disguise && disguise.variants || [])].sort((a, b) => a.order - b.order || a.id - b.id);
        },
        disguiseLabel(disguise) {
            const variants = this.sortedVariants(disguise);
            if (variants.length < 2 || !this.currentDisguiseVariant) {
                return disguise.name;
            }
            return `${disguise.name} · ${this.variantLabel(this.currentDisguiseVariant.name)}`;
        },
        isCurrentVariant(disguise, variant) {
            return this.currentDisguise
                && this.currentDisguise.id === disguise.id
                && this.currentDisguiseVariant
                && this.currentDisguiseVariant.id === variant.id;
        },
        changeDisguise(disguise) {
            this.$refs.disguiseToggle.click();
            this.$emit('disguise-selected', disguise);
        },
        pickVariant(disguise, variant) {
            this.$refs.disguiseToggle.click();
            this.$emit('disguise-selected', disguise, variant);
        }
    }
}
</script>

<style lang="scss" scoped>
    .control-button {
        border-radius: 3px;
        background: rgba(22, 24, 29, 0.75);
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

    .card {
        margin-top: 5px;
        margin-bottom: 5px;
        border-radius: 3px !important;
        background: transparent;
        border: none;
        width: 100%;

        > .card-header {
            background: transparent;
            border-radius: 0;
            border: none;
            padding: 0;
            margin-bottom: 10px;

            .visibility-toggle {
                width: 40px;
                text-align: center;

                .fa-eye-slash {
                    display: none;
                }

                .fa-eye {
                    display: inline;
                }

                &.map-hidden {
                    .fa-eye-slash {
                        display: inline;
                    }

                    .fa-eye {
                        display: none;
                    }
                }
            }

            .name {
                margin-right: 14px;
                width: 313px;

                .disguise-text {
                    margin-left: 5px;
                    min-width: 0;
                    overflow: hidden;
                    text-overflow: ellipsis;
                    white-space: nowrap;
                }
            }

            .name,
            .visibility-toggle {
                &.control-button {
                    width: 100%;
                    padding: 6px 12px;
                    transition: color 0.15s ease-in-out,
                    background-color 0.15s ease-in-out,
                    border-color 0.15s ease-in-out,
                    box-shadow 0.15s ease-in-out;

                    &:hover {
                        background: rgba(22, 24, 29, 0.75);
                    }
                }

                display: flex;
                align-items: center;
                padding: 10px;
                background: rgba(22, 24, 29, 0.75);
                color: #fff;
                cursor: pointer;
                height: 40px;
                border-radius: 3px;

                &.collapsed {
                    .carets {
                        .caret-up {
                            display: none;
                        }

                        .caret-down {
                            display: block;
                        }
                    }
                }

                .carets {
                    display: flex;
                    flex-grow: 1;
                    justify-content: flex-end;

                    .caret-down {
                        display: none;
                    }

                    .caret-up {
                        display: block;
                    }
                }

                &:hover {
                    color: #fff;
                    text-decoration: none;
                    background: #33363a;
                }
            }

            &#header-disguises {
                margin-bottom: 0;
            }
        }

        .card-body {
            padding: 0;

            .col-12 + .col-12 {
                margin-top: 1px;
            }
            .disguise {
                padding: 15px;
                text-align: left;
                color: #fff;
                font-weight: bolder;
                border-radius: 3px;
                border: solid 2px transparent;

                p {
                    margin-bottom: 0;
                }

                &:hover {
                    cursor: pointer;
                    border-color: #fff;
                }
            }
        }
    }

    .variant-row {
        display: flex;
        flex-wrap: wrap;
        gap: 6px;
        margin-top: 8px;
    }

    .variant-choice {
        border: 2px solid rgba(255, 255, 255, 0.55);
        background: rgba(0, 0, 0, 0.55);
        color: #fff;
        border-radius: 3px;
        padding: 2px 8px;
        font-size: 0.85rem;
        font-weight: 700;
        cursor: pointer;

        &.active,
        &:hover {
            border-color: #fff;
            background: rgba(0, 0, 0, 0.8);
        }
    }
</style>