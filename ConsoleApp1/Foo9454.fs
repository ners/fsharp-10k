namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9454 =
    | Foo of Foo9453
    | Bar

[<RequireQualifiedAccess>]
module Foo9454 =
    let foo: Foo9454 = Foo9454.Foo Foo9453.foo

    let tryGetFoo (foo: Foo9454) : Foo9453 option =
        match foo with
        | Foo9454.Foo foo -> Some foo
        | Foo9454.Bar -> None
