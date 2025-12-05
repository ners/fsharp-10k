namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9674 =
    | Foo of Foo9673
    | Bar

[<RequireQualifiedAccess>]
module Foo9674 =
    let foo: Foo9674 = Foo9674.Foo Foo9673.foo

    let tryGetFoo (foo: Foo9674) : Foo9673 option =
        match foo with
        | Foo9674.Foo foo -> Some foo
        | Foo9674.Bar -> None
