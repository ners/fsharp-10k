namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5010 =
    | Foo of Foo5009
    | Bar

[<RequireQualifiedAccess>]
module Foo5010 =
    let foo: Foo5010 = Foo5010.Foo Foo5009.foo

    let tryGetFoo (foo: Foo5010) : Foo5009 option =
        match foo with
        | Foo5010.Foo foo -> Some foo
        | Foo5010.Bar -> None
