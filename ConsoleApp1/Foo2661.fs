namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2661 =
    | Foo of Foo2660
    | Bar

[<RequireQualifiedAccess>]
module Foo2661 =
    let foo: Foo2661 = Foo2661.Foo Foo2660.foo

    let tryGetFoo (foo: Foo2661) : Foo2660 option =
        match foo with
        | Foo2661.Foo foo -> Some foo
        | Foo2661.Bar -> None
