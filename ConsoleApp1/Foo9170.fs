namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9170 =
    | Foo of Foo9169
    | Bar

[<RequireQualifiedAccess>]
module Foo9170 =
    let foo: Foo9170 = Foo9170.Foo Foo9169.foo

    let tryGetFoo (foo: Foo9170) : Foo9169 option =
        match foo with
        | Foo9170.Foo foo -> Some foo
        | Foo9170.Bar -> None
