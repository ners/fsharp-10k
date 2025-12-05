namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5554 =
    | Foo of Foo5553
    | Bar

[<RequireQualifiedAccess>]
module Foo5554 =
    let foo: Foo5554 = Foo5554.Foo Foo5553.foo

    let tryGetFoo (foo: Foo5554) : Foo5553 option =
        match foo with
        | Foo5554.Foo foo -> Some foo
        | Foo5554.Bar -> None
