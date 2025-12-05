namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5399 =
    | Foo of Foo5398
    | Bar

[<RequireQualifiedAccess>]
module Foo5399 =
    let foo: Foo5399 = Foo5399.Foo Foo5398.foo

    let tryGetFoo (foo: Foo5399) : Foo5398 option =
        match foo with
        | Foo5399.Foo foo -> Some foo
        | Foo5399.Bar -> None
