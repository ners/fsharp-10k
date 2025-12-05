namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1021 =
    | Foo of Foo1020
    | Bar

[<RequireQualifiedAccess>]
module Foo1021 =
    let foo: Foo1021 = Foo1021.Foo Foo1020.foo

    let tryGetFoo (foo: Foo1021) : Foo1020 option =
        match foo with
        | Foo1021.Foo foo -> Some foo
        | Foo1021.Bar -> None
