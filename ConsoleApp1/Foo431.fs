namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo431 =
    | Foo of Foo430
    | Bar

[<RequireQualifiedAccess>]
module Foo431 =
    let foo: Foo431 = Foo431.Foo Foo430.foo

    let tryGetFoo (foo: Foo431) : Foo430 option =
        match foo with
        | Foo431.Foo foo -> Some foo
        | Foo431.Bar -> None
