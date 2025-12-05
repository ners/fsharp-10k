namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5544 =
    | Foo of Foo5543
    | Bar

[<RequireQualifiedAccess>]
module Foo5544 =
    let foo: Foo5544 = Foo5544.Foo Foo5543.foo

    let tryGetFoo (foo: Foo5544) : Foo5543 option =
        match foo with
        | Foo5544.Foo foo -> Some foo
        | Foo5544.Bar -> None
