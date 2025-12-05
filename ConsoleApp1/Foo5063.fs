namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5063 =
    | Foo of Foo5062
    | Bar

[<RequireQualifiedAccess>]
module Foo5063 =
    let foo: Foo5063 = Foo5063.Foo Foo5062.foo

    let tryGetFoo (foo: Foo5063) : Foo5062 option =
        match foo with
        | Foo5063.Foo foo -> Some foo
        | Foo5063.Bar -> None
