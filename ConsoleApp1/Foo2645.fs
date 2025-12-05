namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2645 =
    | Foo of Foo2644
    | Bar

[<RequireQualifiedAccess>]
module Foo2645 =
    let foo: Foo2645 = Foo2645.Foo Foo2644.foo

    let tryGetFoo (foo: Foo2645) : Foo2644 option =
        match foo with
        | Foo2645.Foo foo -> Some foo
        | Foo2645.Bar -> None
