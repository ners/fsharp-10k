namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1836 =
    | Foo of Foo1835
    | Bar

[<RequireQualifiedAccess>]
module Foo1836 =
    let foo: Foo1836 = Foo1836.Foo Foo1835.foo

    let tryGetFoo (foo: Foo1836) : Foo1835 option =
        match foo with
        | Foo1836.Foo foo -> Some foo
        | Foo1836.Bar -> None
