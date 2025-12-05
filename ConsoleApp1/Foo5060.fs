namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5060 =
    | Foo of Foo5059
    | Bar

[<RequireQualifiedAccess>]
module Foo5060 =
    let foo: Foo5060 = Foo5060.Foo Foo5059.foo

    let tryGetFoo (foo: Foo5060) : Foo5059 option =
        match foo with
        | Foo5060.Foo foo -> Some foo
        | Foo5060.Bar -> None
