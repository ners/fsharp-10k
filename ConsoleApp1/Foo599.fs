namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo599 =
    | Foo of Foo598
    | Bar

[<RequireQualifiedAccess>]
module Foo599 =
    let foo: Foo599 = Foo599.Foo Foo598.foo

    let tryGetFoo (foo: Foo599) : Foo598 option =
        match foo with
        | Foo599.Foo foo -> Some foo
        | Foo599.Bar -> None
