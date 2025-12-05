namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5700 =
    | Foo of Foo5699
    | Bar

[<RequireQualifiedAccess>]
module Foo5700 =
    let foo: Foo5700 = Foo5700.Foo Foo5699.foo

    let tryGetFoo (foo: Foo5700) : Foo5699 option =
        match foo with
        | Foo5700.Foo foo -> Some foo
        | Foo5700.Bar -> None
