namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5452 =
    | Foo of Foo5451
    | Bar

[<RequireQualifiedAccess>]
module Foo5452 =
    let foo: Foo5452 = Foo5452.Foo Foo5451.foo

    let tryGetFoo (foo: Foo5452) : Foo5451 option =
        match foo with
        | Foo5452.Foo foo -> Some foo
        | Foo5452.Bar -> None
