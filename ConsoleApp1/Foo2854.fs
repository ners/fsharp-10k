namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2854 =
    | Foo of Foo2853
    | Bar

[<RequireQualifiedAccess>]
module Foo2854 =
    let foo: Foo2854 = Foo2854.Foo Foo2853.foo

    let tryGetFoo (foo: Foo2854) : Foo2853 option =
        match foo with
        | Foo2854.Foo foo -> Some foo
        | Foo2854.Bar -> None
