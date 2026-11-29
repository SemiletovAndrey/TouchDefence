using System.Collections.Generic;
using Contexts.Scripts.Utilities.Reactive;
using Gameplay.Features.EntityCore;
using Gameplay.Features.EntityCore.Features.Attack;
using Gameplay.Features.Sensers;
using Persistance.Features.EntityCore;
using Template.Scripts.Utils;

namespace Gameplay.Features.ContactTakeDamage
{
    public class AttackRequestFromContactSystem : IInitializableSystem, IUpdatableSystem
    {
        private Entity _entity;
        private Buffer<Entity> _contacts;
        private ReactiveEvent _startAttackRequest;

        private List<Entity> _processEntities;

        public void OnInit(Entity entity)
        {
            _entity = entity;
            _contacts = entity.Get<ContactEntitiesBuffer>();
            _startAttackRequest = entity.Get<StartAttackRequest>();

            _processEntities = new List<Entity>(_contacts.Items.Length);
        }

        public void OnUpdate(float deltaTime)
        {
            for (int i = 0; i < _contacts.Count; i++)
            {
                Entity contactEntity = _contacts.Items[i];
                if (_processEntities.Contains(contactEntity) == false)
                {
                    _processEntities.Add(contactEntity);

                    if (EntitiesHelper.TryTakeAttackFrom(_entity, contactEntity))
                    {
                        _startAttackRequest.Invoke();
                    }
                }
            }

            for (int i = _processEntities.Count - 1; i >= 0; i--)
            {
                if (ContainInContacts(_processEntities[i]) == false)
                {
                    _processEntities.RemoveAt(i);
                }
            }
        }

        private bool ContainInContacts(Entity contactEntity)
        {
            for (int i = 0; i < _contacts.Count; i++)
            {
                if (_contacts.Items[i] == contactEntity)
                    return true;
            }

            return false;
        }
    }
}