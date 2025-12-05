namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9634 =
    | Foo of Foo9633
    | Bar

[<RequireQualifiedAccess>]
module Foo9634 =
    let foo: Foo9634 = Foo9634.Foo Foo9633.foo

    let tryGetFoo (foo: Foo9634) : Foo9633 option =
        match foo with
        | Foo9634.Foo foo -> Some foo
        | Foo9634.Bar -> None
