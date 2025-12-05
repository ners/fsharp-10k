namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1580 =
    | Foo of Foo1579
    | Bar

[<RequireQualifiedAccess>]
module Foo1580 =
    let foo: Foo1580 = Foo1580.Foo Foo1579.foo

    let tryGetFoo (foo: Foo1580) : Foo1579 option =
        match foo with
        | Foo1580.Foo foo -> Some foo
        | Foo1580.Bar -> None
