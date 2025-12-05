namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2021 =
    | Foo of Foo2020
    | Bar

[<RequireQualifiedAccess>]
module Foo2021 =
    let foo: Foo2021 = Foo2021.Foo Foo2020.foo

    let tryGetFoo (foo: Foo2021) : Foo2020 option =
        match foo with
        | Foo2021.Foo foo -> Some foo
        | Foo2021.Bar -> None
