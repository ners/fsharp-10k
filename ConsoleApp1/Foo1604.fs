namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1604 =
    | Foo of Foo1603
    | Bar

[<RequireQualifiedAccess>]
module Foo1604 =
    let foo: Foo1604 = Foo1604.Foo Foo1603.foo

    let tryGetFoo (foo: Foo1604) : Foo1603 option =
        match foo with
        | Foo1604.Foo foo -> Some foo
        | Foo1604.Bar -> None
