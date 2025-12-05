namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5237 =
    | Foo of Foo5236
    | Bar

[<RequireQualifiedAccess>]
module Foo5237 =
    let foo: Foo5237 = Foo5237.Foo Foo5236.foo

    let tryGetFoo (foo: Foo5237) : Foo5236 option =
        match foo with
        | Foo5237.Foo foo -> Some foo
        | Foo5237.Bar -> None
