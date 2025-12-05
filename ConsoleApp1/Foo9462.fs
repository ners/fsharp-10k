namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9462 =
    | Foo of Foo9461
    | Bar

[<RequireQualifiedAccess>]
module Foo9462 =
    let foo: Foo9462 = Foo9462.Foo Foo9461.foo

    let tryGetFoo (foo: Foo9462) : Foo9461 option =
        match foo with
        | Foo9462.Foo foo -> Some foo
        | Foo9462.Bar -> None
