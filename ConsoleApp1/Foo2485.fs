namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2485 =
    | Foo of Foo2484
    | Bar

[<RequireQualifiedAccess>]
module Foo2485 =
    let foo: Foo2485 = Foo2485.Foo Foo2484.foo

    let tryGetFoo (foo: Foo2485) : Foo2484 option =
        match foo with
        | Foo2485.Foo foo -> Some foo
        | Foo2485.Bar -> None
