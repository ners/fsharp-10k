namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1837 =
    | Foo of Foo1836
    | Bar

[<RequireQualifiedAccess>]
module Foo1837 =
    let foo: Foo1837 = Foo1837.Foo Foo1836.foo

    let tryGetFoo (foo: Foo1837) : Foo1836 option =
        match foo with
        | Foo1837.Foo foo -> Some foo
        | Foo1837.Bar -> None
