namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1437 =
    | Foo of Foo1436
    | Bar

[<RequireQualifiedAccess>]
module Foo1437 =
    let foo: Foo1437 = Foo1437.Foo Foo1436.foo

    let tryGetFoo (foo: Foo1437) : Foo1436 option =
        match foo with
        | Foo1437.Foo foo -> Some foo
        | Foo1437.Bar -> None
