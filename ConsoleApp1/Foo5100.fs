namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5100 =
    | Foo of Foo5099
    | Bar

[<RequireQualifiedAccess>]
module Foo5100 =
    let foo: Foo5100 = Foo5100.Foo Foo5099.foo

    let tryGetFoo (foo: Foo5100) : Foo5099 option =
        match foo with
        | Foo5100.Foo foo -> Some foo
        | Foo5100.Bar -> None
