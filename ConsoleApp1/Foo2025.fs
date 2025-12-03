namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2025 = Foo of Foo2024 | Bar

[<RequireQualifiedAccess>]
module Foo2025 =
    let foo: Foo2025 = Foo2025.Foo Foo2024.foo
