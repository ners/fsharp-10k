namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5656 =
    | Foo of Foo5655
    | Bar

[<RequireQualifiedAccess>]
module Foo5656 =
    let foo: Foo5656 = Foo5656.Foo Foo5655.foo

    let tryGetFoo (foo: Foo5656) : Foo5655 option =
        match foo with
        | Foo5656.Foo foo -> Some foo
        | Foo5656.Bar -> None
