namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1462 =
    | Foo of Foo1461
    | Bar

[<RequireQualifiedAccess>]
module Foo1462 =
    let foo: Foo1462 = Foo1462.Foo Foo1461.foo

    let tryGetFoo (foo: Foo1462) : Foo1461 option =
        match foo with
        | Foo1462.Foo foo -> Some foo
        | Foo1462.Bar -> None
