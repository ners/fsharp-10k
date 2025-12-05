namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6454 =
    | Foo of Foo6453
    | Bar

[<RequireQualifiedAccess>]
module Foo6454 =
    let foo: Foo6454 = Foo6454.Foo Foo6453.foo

    let tryGetFoo (foo: Foo6454) : Foo6453 option =
        match foo with
        | Foo6454.Foo foo -> Some foo
        | Foo6454.Bar -> None
