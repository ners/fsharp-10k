namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4302 =
    | Foo of Foo4301
    | Bar

[<RequireQualifiedAccess>]
module Foo4302 =
    let foo: Foo4302 = Foo4302.Foo Foo4301.foo

    let tryGetFoo (foo: Foo4302) : Foo4301 option =
        match foo with
        | Foo4302.Foo foo -> Some foo
        | Foo4302.Bar -> None
