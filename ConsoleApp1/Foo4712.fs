namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4712 =
    | Foo of Foo4711
    | Bar

[<RequireQualifiedAccess>]
module Foo4712 =
    let foo: Foo4712 = Foo4712.Foo Foo4711.foo

    let tryGetFoo (foo: Foo4712) : Foo4711 option =
        match foo with
        | Foo4712.Foo foo -> Some foo
        | Foo4712.Bar -> None
