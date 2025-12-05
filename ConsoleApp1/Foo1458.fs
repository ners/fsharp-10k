namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1458 =
    | Foo of Foo1457
    | Bar

[<RequireQualifiedAccess>]
module Foo1458 =
    let foo: Foo1458 = Foo1458.Foo Foo1457.foo

    let tryGetFoo (foo: Foo1458) : Foo1457 option =
        match foo with
        | Foo1458.Foo foo -> Some foo
        | Foo1458.Bar -> None
