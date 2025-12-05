namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2531 =
    | Foo of Foo2530
    | Bar

[<RequireQualifiedAccess>]
module Foo2531 =
    let foo: Foo2531 = Foo2531.Foo Foo2530.foo

    let tryGetFoo (foo: Foo2531) : Foo2530 option =
        match foo with
        | Foo2531.Foo foo -> Some foo
        | Foo2531.Bar -> None
