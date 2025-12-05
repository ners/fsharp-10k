namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2453 =
    | Foo of Foo2452
    | Bar

[<RequireQualifiedAccess>]
module Foo2453 =
    let foo: Foo2453 = Foo2453.Foo Foo2452.foo

    let tryGetFoo (foo: Foo2453) : Foo2452 option =
        match foo with
        | Foo2453.Foo foo -> Some foo
        | Foo2453.Bar -> None
