namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5117 =
    | Foo of Foo5116
    | Bar

[<RequireQualifiedAccess>]
module Foo5117 =
    let foo: Foo5117 = Foo5117.Foo Foo5116.foo

    let tryGetFoo (foo: Foo5117) : Foo5116 option =
        match foo with
        | Foo5117.Foo foo -> Some foo
        | Foo5117.Bar -> None
