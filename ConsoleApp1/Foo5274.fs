namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5274 =
    | Foo of Foo5273
    | Bar

[<RequireQualifiedAccess>]
module Foo5274 =
    let foo: Foo5274 = Foo5274.Foo Foo5273.foo

    let tryGetFoo (foo: Foo5274) : Foo5273 option =
        match foo with
        | Foo5274.Foo foo -> Some foo
        | Foo5274.Bar -> None
