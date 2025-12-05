namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2472 =
    | Foo of Foo2471
    | Bar

[<RequireQualifiedAccess>]
module Foo2472 =
    let foo: Foo2472 = Foo2472.Foo Foo2471.foo

    let tryGetFoo (foo: Foo2472) : Foo2471 option =
        match foo with
        | Foo2472.Foo foo -> Some foo
        | Foo2472.Bar -> None
