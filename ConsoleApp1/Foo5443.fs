namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5443 =
    | Foo of Foo5442
    | Bar

[<RequireQualifiedAccess>]
module Foo5443 =
    let foo: Foo5443 = Foo5443.Foo Foo5442.foo

    let tryGetFoo (foo: Foo5443) : Foo5442 option =
        match foo with
        | Foo5443.Foo foo -> Some foo
        | Foo5443.Bar -> None
