namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5151 =
    | Foo of Foo5150
    | Bar

[<RequireQualifiedAccess>]
module Foo5151 =
    let foo: Foo5151 = Foo5151.Foo Foo5150.foo

    let tryGetFoo (foo: Foo5151) : Foo5150 option =
        match foo with
        | Foo5151.Foo foo -> Some foo
        | Foo5151.Bar -> None
