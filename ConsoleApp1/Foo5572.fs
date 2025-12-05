namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5572 =
    | Foo of Foo5571
    | Bar

[<RequireQualifiedAccess>]
module Foo5572 =
    let foo: Foo5572 = Foo5572.Foo Foo5571.foo

    let tryGetFoo (foo: Foo5572) : Foo5571 option =
        match foo with
        | Foo5572.Foo foo -> Some foo
        | Foo5572.Bar -> None
