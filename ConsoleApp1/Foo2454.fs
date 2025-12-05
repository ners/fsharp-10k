namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2454 =
    | Foo of Foo2453
    | Bar

[<RequireQualifiedAccess>]
module Foo2454 =
    let foo: Foo2454 = Foo2454.Foo Foo2453.foo

    let tryGetFoo (foo: Foo2454) : Foo2453 option =
        match foo with
        | Foo2454.Foo foo -> Some foo
        | Foo2454.Bar -> None
