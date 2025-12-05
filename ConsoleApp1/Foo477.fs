namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo477 =
    | Foo of Foo476
    | Bar

[<RequireQualifiedAccess>]
module Foo477 =
    let foo: Foo477 = Foo477.Foo Foo476.foo

    let tryGetFoo (foo: Foo477) : Foo476 option =
        match foo with
        | Foo477.Foo foo -> Some foo
        | Foo477.Bar -> None
