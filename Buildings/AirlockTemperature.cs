using KSerialization;

namespace FastInsulatedSelfSealingAirLock
{
    [SerializationConfig(MemberSerialization.OptIn)]
    public sealed class AirlockTemperature : KMonoBehaviour
    {
        [Serialize]
        private float lastTemperature;

        private float openingTemperature;
        private int openingCallbacks;

        internal static bool IsValid(float temperature) =>
            temperature > 0f && temperature <= 10000f;

        internal void Remember(float temperature)
        {
            if (IsValid(temperature)) lastTemperature = temperature;
        }

        internal float Resolve(float cellTemperature, float internalTemperature, float elementDefault)
        {
            if (IsValid(cellTemperature)) return cellTemperature;
            if (IsValid(lastTemperature)) return lastTemperature;
            if (IsValid(internalTemperature)) return internalTemperature;
            return IsValid(elementDefault) ? elementDefault : 300f;
        }

        internal void BeginOpening(float temperature, int cellCount)
        {
            if (!IsValid(temperature) || cellCount <= 0) return;
            Remember(temperature);
            openingTemperature = temperature;
            openingCallbacks = cellCount;
        }

        internal bool TryGetOpeningTemperature(out float temperature)
        {
            temperature = openingTemperature;
            return openingCallbacks > 0;
        }

        internal bool CompleteOpening(out float temperature)
        {
            if (!TryGetOpeningTemperature(out temperature)) return false;
            openingCallbacks--;
            Remember(temperature);
            return true;
        }
    }
}
