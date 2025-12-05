namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5298 =
    | Foo of Foo5297
    | Bar

[<RequireQualifiedAccess>]
module Foo5298 =
    let foo: Foo5298 = Foo5298.Foo Foo5297.foo

    let tryGetFoo (foo: Foo5298) : Foo5297 option =
        match foo with
        | Foo5298.Foo foo -> Some foo
        | Foo5298.Bar -> None
