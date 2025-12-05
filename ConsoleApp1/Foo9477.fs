namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9477 =
    | Foo of Foo9476
    | Bar

[<RequireQualifiedAccess>]
module Foo9477 =
    let foo: Foo9477 = Foo9477.Foo Foo9476.foo

    let tryGetFoo (foo: Foo9477) : Foo9476 option =
        match foo with
        | Foo9477.Foo foo -> Some foo
        | Foo9477.Bar -> None
