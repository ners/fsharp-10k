namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo572 =
    | Foo of Foo571
    | Bar

[<RequireQualifiedAccess>]
module Foo572 =
    let foo: Foo572 = Foo572.Foo Foo571.foo

    let tryGetFoo (foo: Foo572) : Foo571 option =
        match foo with
        | Foo572.Foo foo -> Some foo
        | Foo572.Bar -> None
