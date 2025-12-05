namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9459 =
    | Foo of Foo9458
    | Bar

[<RequireQualifiedAccess>]
module Foo9459 =
    let foo: Foo9459 = Foo9459.Foo Foo9458.foo

    let tryGetFoo (foo: Foo9459) : Foo9458 option =
        match foo with
        | Foo9459.Foo foo -> Some foo
        | Foo9459.Bar -> None
