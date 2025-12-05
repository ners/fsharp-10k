namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4160 =
    | Foo of Foo4159
    | Bar

[<RequireQualifiedAccess>]
module Foo4160 =
    let foo: Foo4160 = Foo4160.Foo Foo4159.foo

    let tryGetFoo (foo: Foo4160) : Foo4159 option =
        match foo with
        | Foo4160.Foo foo -> Some foo
        | Foo4160.Bar -> None
