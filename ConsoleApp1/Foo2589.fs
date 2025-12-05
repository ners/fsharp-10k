namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2589 =
    | Foo of Foo2588
    | Bar

[<RequireQualifiedAccess>]
module Foo2589 =
    let foo: Foo2589 = Foo2589.Foo Foo2588.foo

    let tryGetFoo (foo: Foo2589) : Foo2588 option =
        match foo with
        | Foo2589.Foo foo -> Some foo
        | Foo2589.Bar -> None
