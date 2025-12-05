namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1807 =
    | Foo of Foo1806
    | Bar

[<RequireQualifiedAccess>]
module Foo1807 =
    let foo: Foo1807 = Foo1807.Foo Foo1806.foo

    let tryGetFoo (foo: Foo1807) : Foo1806 option =
        match foo with
        | Foo1807.Foo foo -> Some foo
        | Foo1807.Bar -> None
