namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5213 =
    | Foo of Foo5212
    | Bar

[<RequireQualifiedAccess>]
module Foo5213 =
    let foo: Foo5213 = Foo5213.Foo Foo5212.foo

    let tryGetFoo (foo: Foo5213) : Foo5212 option =
        match foo with
        | Foo5213.Foo foo -> Some foo
        | Foo5213.Bar -> None
