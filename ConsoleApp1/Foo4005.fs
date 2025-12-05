namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4005 =
    | Foo of Foo4004
    | Bar

[<RequireQualifiedAccess>]
module Foo4005 =
    let foo: Foo4005 = Foo4005.Foo Foo4004.foo

    let tryGetFoo (foo: Foo4005) : Foo4004 option =
        match foo with
        | Foo4005.Foo foo -> Some foo
        | Foo4005.Bar -> None
