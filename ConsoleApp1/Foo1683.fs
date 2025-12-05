namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1683 =
    | Foo of Foo1682
    | Bar

[<RequireQualifiedAccess>]
module Foo1683 =
    let foo: Foo1683 = Foo1683.Foo Foo1682.foo

    let tryGetFoo (foo: Foo1683) : Foo1682 option =
        match foo with
        | Foo1683.Foo foo -> Some foo
        | Foo1683.Bar -> None
