namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5536 =
    | Foo of Foo5535
    | Bar

[<RequireQualifiedAccess>]
module Foo5536 =
    let foo: Foo5536 = Foo5536.Foo Foo5535.foo

    let tryGetFoo (foo: Foo5536) : Foo5535 option =
        match foo with
        | Foo5536.Foo foo -> Some foo
        | Foo5536.Bar -> None
