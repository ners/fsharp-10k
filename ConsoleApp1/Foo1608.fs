namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1608 =
    | Foo of Foo1607
    | Bar

[<RequireQualifiedAccess>]
module Foo1608 =
    let foo: Foo1608 = Foo1608.Foo Foo1607.foo

    let tryGetFoo (foo: Foo1608) : Foo1607 option =
        match foo with
        | Foo1608.Foo foo -> Some foo
        | Foo1608.Bar -> None
