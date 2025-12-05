namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5200 =
    | Foo of Foo5199
    | Bar

[<RequireQualifiedAccess>]
module Foo5200 =
    let foo: Foo5200 = Foo5200.Foo Foo5199.foo

    let tryGetFoo (foo: Foo5200) : Foo5199 option =
        match foo with
        | Foo5200.Foo foo -> Some foo
        | Foo5200.Bar -> None
