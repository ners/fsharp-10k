namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo336 =
    | Foo of Foo335
    | Bar

[<RequireQualifiedAccess>]
module Foo336 =
    let foo: Foo336 = Foo336.Foo Foo335.foo

    let tryGetFoo (foo: Foo336) : Foo335 option =
        match foo with
        | Foo336.Foo foo -> Some foo
        | Foo336.Bar -> None
