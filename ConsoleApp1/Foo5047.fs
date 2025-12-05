namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5047 =
    | Foo of Foo5046
    | Bar

[<RequireQualifiedAccess>]
module Foo5047 =
    let foo: Foo5047 = Foo5047.Foo Foo5046.foo

    let tryGetFoo (foo: Foo5047) : Foo5046 option =
        match foo with
        | Foo5047.Foo foo -> Some foo
        | Foo5047.Bar -> None
