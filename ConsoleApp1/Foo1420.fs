namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1420 =
    | Foo of Foo1419
    | Bar

[<RequireQualifiedAccess>]
module Foo1420 =
    let foo: Foo1420 = Foo1420.Foo Foo1419.foo

    let tryGetFoo (foo: Foo1420) : Foo1419 option =
        match foo with
        | Foo1420.Foo foo -> Some foo
        | Foo1420.Bar -> None
