namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5116 =
    | Foo of Foo5115
    | Bar

[<RequireQualifiedAccess>]
module Foo5116 =
    let foo: Foo5116 = Foo5116.Foo Foo5115.foo

    let tryGetFoo (foo: Foo5116) : Foo5115 option =
        match foo with
        | Foo5116.Foo foo -> Some foo
        | Foo5116.Bar -> None
