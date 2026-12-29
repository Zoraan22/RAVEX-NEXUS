#include <string>
#include <string_view>

#if defined(_WIN32)
#define RAVEX_NATIVE_API __declspec(dllexport)
#else
#define RAVEX_NATIVE_API
#endif

extern "C" RAVEX_NATIVE_API const char* ravex_native_signature() {
    return "RAVEX-NEXUS-NATIVE-HELPER-CXX20";
}
