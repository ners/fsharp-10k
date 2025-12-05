namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9774 =
    | Foo of Foo9773
    | Bar

[<RequireQualifiedAccess>]
module Foo9774 =
    let foo: Foo9774 = Foo9774.Foo Foo9773.foo

    let tryGetFoo (foo: Foo9774) : Foo9773 option =
        match foo with
        | Foo9774.Foo foo -> Some foo
        | Foo9774.Bar -> None
