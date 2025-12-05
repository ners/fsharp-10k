namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5118 =
    | Foo of Foo5117
    | Bar

[<RequireQualifiedAccess>]
module Foo5118 =
    let foo: Foo5118 = Foo5118.Foo Foo5117.foo

    let tryGetFoo (foo: Foo5118) : Foo5117 option =
        match foo with
        | Foo5118.Foo foo -> Some foo
        | Foo5118.Bar -> None
