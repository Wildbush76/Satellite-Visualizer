using System.Collections.Generic;
using System.Data;
using System.Linq;
using Assets.Scripts.Satellite;
using Assets.Scripts.Satellite.Config;
using Unity.Properties;
using UnityEngine;
using UnityEngine.UIElements;

namespace Assets.Scripts.UI
{
    public partial class UiManager : MonoBehaviour
    {

        private interface ICategoryOrConstellation
        {
            public string Name { get; }
            public bool Enabled { get; set; }
        }
        private class Category : ICategoryOrConstellation
        {
            public string Name { get; }
            [CreateProperty]
            public bool Enabled
            {
                get => constellations.Any(x => x.Enabled);

                set
                {
                    foreach (var constellation in constellations)
                        constellation.Enabled = value;
                }
            }

            public readonly IReadOnlyCollection<Constellation> constellations;
            public Category(string name, IReadOnlyCollection<Constellation> constellations)
            {
                Name = name;
                this.constellations = constellations;
            }
        }
        private class Constellation : ICategoryOrConstellation
        {
            private readonly GameObject obj;
            public string Name { get; }
            [CreateProperty]
            public bool Enabled
            {
                get => obj.activeInHierarchy;
                set => obj.SetActive(value);
            }

            public Constellation(string name, string celestrakId)
            {
                Name = name;
                if (SatelliteManager.Instance.constellations.TryGetValue(celestrakId, out var constellation))
                {
                    obj = constellation.gameObject;
                }
                else
                {
                    obj = null;
                    Debug.LogError($"Failed to find constellation Name:{name} ID:{celestrakId}");
                }

            }
        }


        private void SetupSatelliteVisualControls(MultiColumnTreeView tree)
        {
            tree.SetRootItems(GetSatelliteVisualRoots());

            var nameColumn = tree.columns["name"];
            nameColumn.makeCell = () => new Label();
            nameColumn.bindCell = (element, index) => (element as Label).text = tree.GetItemDataForIndex<ICategoryOrConstellation>(index).Name;


            var enabledColumn = tree.columns["enabled"];
            enabledColumn.makeCell = () => new Toggle();
            enabledColumn.bindCell = (element, index) =>
            {
                var toggle = element as Toggle;
                var itemData = tree.GetItemDataForIndex<ICategoryOrConstellation>(index);

                toggle.dataSource = itemData;

                toggle.SetBinding("value", new DataBinding
                {
                    dataSourcePath = new PropertyPath(nameof(ICategoryOrConstellation.Enabled)),
                    bindingMode = BindingMode.TwoWay
                });
            };

            enabledColumn.unbindCell = (element, index) =>
            {
                var toggle = element as Toggle;
                toggle.ClearBinding("value");
                toggle.dataSource = null;
            };
        }

        private List<Category> GetCategoriesAsUiType()
        {
            List<Category> categories = new(SatelliteCategoryConfig.ALL_CATEGORIES.Count);
            foreach (var catConfig in SatelliteCategoryConfig.ALL_CATEGORIES)
            {
                List<Constellation> constellations = new(catConfig.Members.Count);
                foreach (var constellationConfig in catConfig.Members)
                {
                    constellations.Add(new Constellation(constellationConfig.Name, constellationConfig.CelestrakId));
                }
                categories.Add(new Category(catConfig.Name, constellations));
            }
            return categories;
        }
        private List<TreeViewItemData<ICategoryOrConstellation>> GetSatelliteVisualRoots()
        {
            int id = 0;
            List<TreeViewItemData<ICategoryOrConstellation>> roots = new(SatelliteCategoryConfig.ALL_CATEGORIES.Count);
            foreach (var category in GetCategoriesAsUiType())
            {
                List<TreeViewItemData<ICategoryOrConstellation>> constellationsItemData = new(category.constellations.Count);
                foreach (var constellation in category.constellations)
                    constellationsItemData.Add(new TreeViewItemData<ICategoryOrConstellation>(id++, constellation));

                roots.Add(new TreeViewItemData<ICategoryOrConstellation>(id++, category, constellationsItemData));
            }
            return roots;
        }
    }
}