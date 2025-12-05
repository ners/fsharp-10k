namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2694 =
    | Foo of Foo2693
    | Bar

[<RequireQualifiedAccess>]
module Foo2694 =
    let foo: Foo2694 = Foo2694.Foo Foo2693.foo

    let tryGetFoo (foo: Foo2694) : Foo2693 option =
        match foo with
        | Foo2694.Foo foo -> Some foo
        | Foo2694.Bar -> None
