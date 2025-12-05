namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4004 =
    | Foo of Foo4003
    | Bar

[<RequireQualifiedAccess>]
module Foo4004 =
    let foo: Foo4004 = Foo4004.Foo Foo4003.foo

    let tryGetFoo (foo: Foo4004) : Foo4003 option =
        match foo with
        | Foo4004.Foo foo -> Some foo
        | Foo4004.Bar -> None
