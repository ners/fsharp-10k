namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5088 =
    | Foo of Foo5087
    | Bar

[<RequireQualifiedAccess>]
module Foo5088 =
    let foo: Foo5088 = Foo5088.Foo Foo5087.foo

    let tryGetFoo (foo: Foo5088) : Foo5087 option =
        match foo with
        | Foo5088.Foo foo -> Some foo
        | Foo5088.Bar -> None
