namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4279 =
    | Foo of Foo4278
    | Bar

[<RequireQualifiedAccess>]
module Foo4279 =
    let foo: Foo4279 = Foo4279.Foo Foo4278.foo

    let tryGetFoo (foo: Foo4279) : Foo4278 option =
        match foo with
        | Foo4279.Foo foo -> Some foo
        | Foo4279.Bar -> None
