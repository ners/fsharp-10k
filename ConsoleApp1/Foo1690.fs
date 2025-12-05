namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1690 =
    | Foo of Foo1689
    | Bar

[<RequireQualifiedAccess>]
module Foo1690 =
    let foo: Foo1690 = Foo1690.Foo Foo1689.foo

    let tryGetFoo (foo: Foo1690) : Foo1689 option =
        match foo with
        | Foo1690.Foo foo -> Some foo
        | Foo1690.Bar -> None
