namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5537 =
    | Foo of Foo5536
    | Bar

[<RequireQualifiedAccess>]
module Foo5537 =
    let foo: Foo5537 = Foo5537.Foo Foo5536.foo

    let tryGetFoo (foo: Foo5537) : Foo5536 option =
        match foo with
        | Foo5537.Foo foo -> Some foo
        | Foo5537.Bar -> None
