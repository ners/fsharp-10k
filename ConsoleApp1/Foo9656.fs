namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9656 =
    | Foo of Foo9655
    | Bar

[<RequireQualifiedAccess>]
module Foo9656 =
    let foo: Foo9656 = Foo9656.Foo Foo9655.foo

    let tryGetFoo (foo: Foo9656) : Foo9655 option =
        match foo with
        | Foo9656.Foo foo -> Some foo
        | Foo9656.Bar -> None
