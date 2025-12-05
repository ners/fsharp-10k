namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9637 =
    | Foo of Foo9636
    | Bar

[<RequireQualifiedAccess>]
module Foo9637 =
    let foo: Foo9637 = Foo9637.Foo Foo9636.foo

    let tryGetFoo (foo: Foo9637) : Foo9636 option =
        match foo with
        | Foo9637.Foo foo -> Some foo
        | Foo9637.Bar -> None
