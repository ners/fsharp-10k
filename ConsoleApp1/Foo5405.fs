namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5405 =
    | Foo of Foo5404
    | Bar

[<RequireQualifiedAccess>]
module Foo5405 =
    let foo: Foo5405 = Foo5405.Foo Foo5404.foo

    let tryGetFoo (foo: Foo5405) : Foo5404 option =
        match foo with
        | Foo5405.Foo foo -> Some foo
        | Foo5405.Bar -> None
