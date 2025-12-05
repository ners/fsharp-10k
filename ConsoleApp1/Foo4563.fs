namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4563 =
    | Foo of Foo4562
    | Bar

[<RequireQualifiedAccess>]
module Foo4563 =
    let foo: Foo4563 = Foo4563.Foo Foo4562.foo

    let tryGetFoo (foo: Foo4563) : Foo4562 option =
        match foo with
        | Foo4563.Foo foo -> Some foo
        | Foo4563.Bar -> None
