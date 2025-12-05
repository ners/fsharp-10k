namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2024 =
    | Foo of Foo2023
    | Bar

[<RequireQualifiedAccess>]
module Foo2024 =
    let foo: Foo2024 = Foo2024.Foo Foo2023.foo

    let tryGetFoo (foo: Foo2024) : Foo2023 option =
        match foo with
        | Foo2024.Foo foo -> Some foo
        | Foo2024.Bar -> None
