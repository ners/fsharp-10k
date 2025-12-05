namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1760 =
    | Foo of Foo1759
    | Bar

[<RequireQualifiedAccess>]
module Foo1760 =
    let foo: Foo1760 = Foo1760.Foo Foo1759.foo

    let tryGetFoo (foo: Foo1760) : Foo1759 option =
        match foo with
        | Foo1760.Foo foo -> Some foo
        | Foo1760.Bar -> None
