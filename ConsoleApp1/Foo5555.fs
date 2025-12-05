namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5555 =
    | Foo of Foo5554
    | Bar

[<RequireQualifiedAccess>]
module Foo5555 =
    let foo: Foo5555 = Foo5555.Foo Foo5554.foo

    let tryGetFoo (foo: Foo5555) : Foo5554 option =
        match foo with
        | Foo5555.Foo foo -> Some foo
        | Foo5555.Bar -> None
