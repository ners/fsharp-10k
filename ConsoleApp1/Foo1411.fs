namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1411 =
    | Foo of Foo1410
    | Bar

[<RequireQualifiedAccess>]
module Foo1411 =
    let foo: Foo1411 = Foo1411.Foo Foo1410.foo

    let tryGetFoo (foo: Foo1411) : Foo1410 option =
        match foo with
        | Foo1411.Foo foo -> Some foo
        | Foo1411.Bar -> None
