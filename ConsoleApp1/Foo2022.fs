namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2022 =
    | Foo of Foo2021
    | Bar

[<RequireQualifiedAccess>]
module Foo2022 =
    let foo: Foo2022 = Foo2022.Foo Foo2021.foo

    let tryGetFoo (foo: Foo2022) : Foo2021 option =
        match foo with
        | Foo2022.Foo foo -> Some foo
        | Foo2022.Bar -> None
