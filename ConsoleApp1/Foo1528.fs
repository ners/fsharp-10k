namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1528 =
    | Foo of Foo1527
    | Bar

[<RequireQualifiedAccess>]
module Foo1528 =
    let foo: Foo1528 = Foo1528.Foo Foo1527.foo

    let tryGetFoo (foo: Foo1528) : Foo1527 option =
        match foo with
        | Foo1528.Foo foo -> Some foo
        | Foo1528.Bar -> None
