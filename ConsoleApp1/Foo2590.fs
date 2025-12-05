namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2590 =
    | Foo of Foo2589
    | Bar

[<RequireQualifiedAccess>]
module Foo2590 =
    let foo: Foo2590 = Foo2590.Foo Foo2589.foo

    let tryGetFoo (foo: Foo2590) : Foo2589 option =
        match foo with
        | Foo2590.Foo foo -> Some foo
        | Foo2590.Bar -> None
