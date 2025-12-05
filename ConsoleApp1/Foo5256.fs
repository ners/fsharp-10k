namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5256 =
    | Foo of Foo5255
    | Bar

[<RequireQualifiedAccess>]
module Foo5256 =
    let foo: Foo5256 = Foo5256.Foo Foo5255.foo

    let tryGetFoo (foo: Foo5256) : Foo5255 option =
        match foo with
        | Foo5256.Foo foo -> Some foo
        | Foo5256.Bar -> None
