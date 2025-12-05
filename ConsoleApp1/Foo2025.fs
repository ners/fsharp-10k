namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2025 =
    | Foo of Foo2024
    | Bar

[<RequireQualifiedAccess>]
module Foo2025 =
    let foo: Foo2025 = Foo2025.Foo Foo2024.foo

    let tryGetFoo (foo: Foo2025) : Foo2024 option =
        match foo with
        | Foo2025.Foo foo -> Some foo
        | Foo2025.Bar -> None
