namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9373 =
    | Foo of Foo9372
    | Bar

[<RequireQualifiedAccess>]
module Foo9373 =
    let foo: Foo9373 = Foo9373.Foo Foo9372.foo

    let tryGetFoo (foo: Foo9373) : Foo9372 option =
        match foo with
        | Foo9373.Foo foo -> Some foo
        | Foo9373.Bar -> None
