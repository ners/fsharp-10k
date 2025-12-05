namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1830 =
    | Foo of Foo1829
    | Bar

[<RequireQualifiedAccess>]
module Foo1830 =
    let foo: Foo1830 = Foo1830.Foo Foo1829.foo

    let tryGetFoo (foo: Foo1830) : Foo1829 option =
        match foo with
        | Foo1830.Foo foo -> Some foo
        | Foo1830.Bar -> None
