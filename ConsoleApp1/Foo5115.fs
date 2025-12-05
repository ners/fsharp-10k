namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5115 =
    | Foo of Foo5114
    | Bar

[<RequireQualifiedAccess>]
module Foo5115 =
    let foo: Foo5115 = Foo5115.Foo Foo5114.foo

    let tryGetFoo (foo: Foo5115) : Foo5114 option =
        match foo with
        | Foo5115.Foo foo -> Some foo
        | Foo5115.Bar -> None
