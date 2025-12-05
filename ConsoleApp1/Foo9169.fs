namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9169 =
    | Foo of Foo9168
    | Bar

[<RequireQualifiedAccess>]
module Foo9169 =
    let foo: Foo9169 = Foo9169.Foo Foo9168.foo

    let tryGetFoo (foo: Foo9169) : Foo9168 option =
        match foo with
        | Foo9169.Foo foo -> Some foo
        | Foo9169.Bar -> None
