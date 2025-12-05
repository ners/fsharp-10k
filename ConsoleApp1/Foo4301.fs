namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4301 =
    | Foo of Foo4300
    | Bar

[<RequireQualifiedAccess>]
module Foo4301 =
    let foo: Foo4301 = Foo4301.Foo Foo4300.foo

    let tryGetFoo (foo: Foo4301) : Foo4300 option =
        match foo with
        | Foo4301.Foo foo -> Some foo
        | Foo4301.Bar -> None
