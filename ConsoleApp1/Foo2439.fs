namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2439 =
    | Foo of Foo2438
    | Bar

[<RequireQualifiedAccess>]
module Foo2439 =
    let foo: Foo2439 = Foo2439.Foo Foo2438.foo

    let tryGetFoo (foo: Foo2439) : Foo2438 option =
        match foo with
        | Foo2439.Foo foo -> Some foo
        | Foo2439.Bar -> None
