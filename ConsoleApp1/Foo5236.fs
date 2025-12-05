namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5236 =
    | Foo of Foo5235
    | Bar

[<RequireQualifiedAccess>]
module Foo5236 =
    let foo: Foo5236 = Foo5236.Foo Foo5235.foo

    let tryGetFoo (foo: Foo5236) : Foo5235 option =
        match foo with
        | Foo5236.Foo foo -> Some foo
        | Foo5236.Bar -> None
