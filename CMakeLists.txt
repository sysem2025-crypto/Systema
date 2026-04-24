cmake_minimum_required(VERSION 3.20)

project(ModusClient LANGUAGES CXX)

set(CMAKE_CXX_STANDARD 17)
set(CMAKE_CXX_STANDARD_REQUIRED ON)
set(CMAKE_CXX_EXTENSIONS OFF)

add_executable(modus_client
    src/app/main.cpp
    src/infra/DynamicLibrary.cpp
    src/adapters/GeniusAdapter.cpp
    src/adapters/DlmsAdapter.cpp
)

target_include_directories(modus_client
    PRIVATE
        include
)

target_compile_definitions(modus_client
    PRIVATE
        UNICODE
        _UNICODE
)
