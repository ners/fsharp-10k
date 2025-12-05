namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4051 =
    | Foo of Foo4050
    | Bar

[<RequireQualifiedAccess>]
module Foo4051 =
    let foo: Foo4051 = Foo4051.Foo Foo4050.foo

    let tryGetFoo (foo: Foo4051) : Foo4050 option =
        match foo with
        | Foo4051.Foo foo -> Some foo
        | Foo4051.Bar -> None
