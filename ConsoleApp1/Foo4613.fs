namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4613 =
    | Foo of Foo4612
    | Bar

[<RequireQualifiedAccess>]
module Foo4613 =
    let foo: Foo4613 = Foo4613.Foo Foo4612.foo

    let tryGetFoo (foo: Foo4613) : Foo4612 option =
        match foo with
        | Foo4613.Foo foo -> Some foo
        | Foo4613.Bar -> None
