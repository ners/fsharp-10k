namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5564 =
    | Foo of Foo5563
    | Bar

[<RequireQualifiedAccess>]
module Foo5564 =
    let foo: Foo5564 = Foo5564.Foo Foo5563.foo

    let tryGetFoo (foo: Foo5564) : Foo5563 option =
        match foo with
        | Foo5564.Foo foo -> Some foo
        | Foo5564.Bar -> None
