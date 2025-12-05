namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2674 =
    | Foo of Foo2673
    | Bar

[<RequireQualifiedAccess>]
module Foo2674 =
    let foo: Foo2674 = Foo2674.Foo Foo2673.foo

    let tryGetFoo (foo: Foo2674) : Foo2673 option =
        match foo with
        | Foo2674.Foo foo -> Some foo
        | Foo2674.Bar -> None
