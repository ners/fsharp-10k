namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo302 =
    | Foo of Foo301
    | Bar

[<RequireQualifiedAccess>]
module Foo302 =
    let foo: Foo302 = Foo302.Foo Foo301.foo

    let tryGetFoo (foo: Foo302) : Foo301 option =
        match foo with
        | Foo302.Foo foo -> Some foo
        | Foo302.Bar -> None
