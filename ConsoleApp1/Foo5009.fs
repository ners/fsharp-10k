namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5009 =
    | Foo of Foo5008
    | Bar

[<RequireQualifiedAccess>]
module Foo5009 =
    let foo: Foo5009 = Foo5009.Foo Foo5008.foo

    let tryGetFoo (foo: Foo5009) : Foo5008 option =
        match foo with
        | Foo5009.Foo foo -> Some foo
        | Foo5009.Bar -> None
