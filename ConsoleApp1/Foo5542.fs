namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5542 =
    | Foo of Foo5541
    | Bar

[<RequireQualifiedAccess>]
module Foo5542 =
    let foo: Foo5542 = Foo5542.Foo Foo5541.foo

    let tryGetFoo (foo: Foo5542) : Foo5541 option =
        match foo with
        | Foo5542.Foo foo -> Some foo
        | Foo5542.Bar -> None
