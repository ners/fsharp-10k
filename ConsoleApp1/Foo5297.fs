namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5297 =
    | Foo of Foo5296
    | Bar

[<RequireQualifiedAccess>]
module Foo5297 =
    let foo: Foo5297 = Foo5297.Foo Foo5296.foo

    let tryGetFoo (foo: Foo5297) : Foo5296 option =
        match foo with
        | Foo5297.Foo foo -> Some foo
        | Foo5297.Bar -> None
