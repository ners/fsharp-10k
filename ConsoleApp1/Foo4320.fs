namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4320 =
    | Foo of Foo4319
    | Bar

[<RequireQualifiedAccess>]
module Foo4320 =
    let foo: Foo4320 = Foo4320.Foo Foo4319.foo

    let tryGetFoo (foo: Foo4320) : Foo4319 option =
        match foo with
        | Foo4320.Foo foo -> Some foo
        | Foo4320.Bar -> None
