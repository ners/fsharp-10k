namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5131 =
    | Foo of Foo5130
    | Bar

[<RequireQualifiedAccess>]
module Foo5131 =
    let foo: Foo5131 = Foo5131.Foo Foo5130.foo

    let tryGetFoo (foo: Foo5131) : Foo5130 option =
        match foo with
        | Foo5131.Foo foo -> Some foo
        | Foo5131.Bar -> None
