namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4564 =
    | Foo of Foo4563
    | Bar

[<RequireQualifiedAccess>]
module Foo4564 =
    let foo: Foo4564 = Foo4564.Foo Foo4563.foo

    let tryGetFoo (foo: Foo4564) : Foo4563 option =
        match foo with
        | Foo4564.Foo foo -> Some foo
        | Foo4564.Bar -> None
