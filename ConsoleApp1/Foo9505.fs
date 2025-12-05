namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9505 =
    | Foo of Foo9504
    | Bar

[<RequireQualifiedAccess>]
module Foo9505 =
    let foo: Foo9505 = Foo9505.Foo Foo9504.foo

    let tryGetFoo (foo: Foo9505) : Foo9504 option =
        match foo with
        | Foo9505.Foo foo -> Some foo
        | Foo9505.Bar -> None
