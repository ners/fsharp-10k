namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1609 =
    | Foo of Foo1608
    | Bar

[<RequireQualifiedAccess>]
module Foo1609 =
    let foo: Foo1609 = Foo1609.Foo Foo1608.foo

    let tryGetFoo (foo: Foo1609) : Foo1608 option =
        match foo with
        | Foo1609.Foo foo -> Some foo
        | Foo1609.Bar -> None
