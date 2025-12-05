namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9351 =
    | Foo of Foo9350
    | Bar

[<RequireQualifiedAccess>]
module Foo9351 =
    let foo: Foo9351 = Foo9351.Foo Foo9350.foo

    let tryGetFoo (foo: Foo9351) : Foo9350 option =
        match foo with
        | Foo9351.Foo foo -> Some foo
        | Foo9351.Bar -> None
