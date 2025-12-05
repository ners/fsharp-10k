namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5593 =
    | Foo of Foo5592
    | Bar

[<RequireQualifiedAccess>]
module Foo5593 =
    let foo: Foo5593 = Foo5593.Foo Foo5592.foo

    let tryGetFoo (foo: Foo5593) : Foo5592 option =
        match foo with
        | Foo5593.Foo foo -> Some foo
        | Foo5593.Bar -> None
