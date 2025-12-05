namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2440 =
    | Foo of Foo2439
    | Bar

[<RequireQualifiedAccess>]
module Foo2440 =
    let foo: Foo2440 = Foo2440.Foo Foo2439.foo

    let tryGetFoo (foo: Foo2440) : Foo2439 option =
        match foo with
        | Foo2440.Foo foo -> Some foo
        | Foo2440.Bar -> None
