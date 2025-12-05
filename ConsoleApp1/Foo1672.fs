namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1672 =
    | Foo of Foo1671
    | Bar

[<RequireQualifiedAccess>]
module Foo1672 =
    let foo: Foo1672 = Foo1672.Foo Foo1671.foo

    let tryGetFoo (foo: Foo1672) : Foo1671 option =
        match foo with
        | Foo1672.Foo foo -> Some foo
        | Foo1672.Bar -> None
