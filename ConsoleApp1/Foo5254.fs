namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5254 =
    | Foo of Foo5253
    | Bar

[<RequireQualifiedAccess>]
module Foo5254 =
    let foo: Foo5254 = Foo5254.Foo Foo5253.foo

    let tryGetFoo (foo: Foo5254) : Foo5253 option =
        match foo with
        | Foo5254.Foo foo -> Some foo
        | Foo5254.Bar -> None
