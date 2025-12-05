namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1771 =
    | Foo of Foo1770
    | Bar

[<RequireQualifiedAccess>]
module Foo1771 =
    let foo: Foo1771 = Foo1771.Foo Foo1770.foo

    let tryGetFoo (foo: Foo1771) : Foo1770 option =
        match foo with
        | Foo1771.Foo foo -> Some foo
        | Foo1771.Bar -> None
