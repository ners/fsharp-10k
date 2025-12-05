namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2655 =
    | Foo of Foo2654
    | Bar

[<RequireQualifiedAccess>]
module Foo2655 =
    let foo: Foo2655 = Foo2655.Foo Foo2654.foo

    let tryGetFoo (foo: Foo2655) : Foo2654 option =
        match foo with
        | Foo2655.Foo foo -> Some foo
        | Foo2655.Bar -> None
