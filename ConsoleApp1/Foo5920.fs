namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5920 =
    | Foo of Foo5919
    | Bar

[<RequireQualifiedAccess>]
module Foo5920 =
    let foo: Foo5920 = Foo5920.Foo Foo5919.foo

    let tryGetFoo (foo: Foo5920) : Foo5919 option =
        match foo with
        | Foo5920.Foo foo -> Some foo
        | Foo5920.Bar -> None
