namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2024 = Foo of Foo2023 | Bar

[<RequireQualifiedAccess>]
module Foo2024 =
    let foo: Foo2024 = Foo2024.Foo Foo2023.foo
