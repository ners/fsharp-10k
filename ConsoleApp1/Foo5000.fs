namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5000 =
    | Foo of Foo4999
    | Bar

[<RequireQualifiedAccess>]
module Foo5000 =
    let foo: Foo5000 = Foo5000.Foo Foo4999.foo

    let tryGetFoo (foo: Foo5000) : Foo4999 option =
        match foo with
        | Foo5000.Foo foo -> Some foo
        | Foo5000.Bar -> None
