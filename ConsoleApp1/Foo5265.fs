namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5265 =
    | Foo of Foo5264
    | Bar

[<RequireQualifiedAccess>]
module Foo5265 =
    let foo: Foo5265 = Foo5265.Foo Foo5264.foo

    let tryGetFoo (foo: Foo5265) : Foo5264 option =
        match foo with
        | Foo5265.Foo foo -> Some foo
        | Foo5265.Bar -> None
