namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1022 =
    | Foo of Foo1021
    | Bar

[<RequireQualifiedAccess>]
module Foo1022 =
    let foo: Foo1022 = Foo1022.Foo Foo1021.foo

    let tryGetFoo (foo: Foo1022) : Foo1021 option =
        match foo with
        | Foo1022.Foo foo -> Some foo
        | Foo1022.Bar -> None
