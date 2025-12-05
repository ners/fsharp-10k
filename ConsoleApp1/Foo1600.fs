namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1600 =
    | Foo of Foo1599
    | Bar

[<RequireQualifiedAccess>]
module Foo1600 =
    let foo: Foo1600 = Foo1600.Foo Foo1599.foo

    let tryGetFoo (foo: Foo1600) : Foo1599 option =
        match foo with
        | Foo1600.Foo foo -> Some foo
        | Foo1600.Bar -> None
