namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5288 =
    | Foo of Foo5287
    | Bar

[<RequireQualifiedAccess>]
module Foo5288 =
    let foo: Foo5288 = Foo5288.Foo Foo5287.foo

    let tryGetFoo (foo: Foo5288) : Foo5287 option =
        match foo with
        | Foo5288.Foo foo -> Some foo
        | Foo5288.Bar -> None
