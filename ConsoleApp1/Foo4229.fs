namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4229 =
    | Foo of Foo4228
    | Bar

[<RequireQualifiedAccess>]
module Foo4229 =
    let foo: Foo4229 = Foo4229.Foo Foo4228.foo

    let tryGetFoo (foo: Foo4229) : Foo4228 option =
        match foo with
        | Foo4229.Foo foo -> Some foo
        | Foo4229.Bar -> None
