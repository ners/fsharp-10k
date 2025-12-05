namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4303 =
    | Foo of Foo4302
    | Bar

[<RequireQualifiedAccess>]
module Foo4303 =
    let foo: Foo4303 = Foo4303.Foo Foo4302.foo

    let tryGetFoo (foo: Foo4303) : Foo4302 option =
        match foo with
        | Foo4303.Foo foo -> Some foo
        | Foo4303.Bar -> None
