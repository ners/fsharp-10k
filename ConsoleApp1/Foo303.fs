namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo303 =
    | Foo of Foo302
    | Bar

[<RequireQualifiedAccess>]
module Foo303 =
    let foo: Foo303 = Foo303.Foo Foo302.foo

    let tryGetFoo (foo: Foo303) : Foo302 option =
        match foo with
        | Foo303.Foo foo -> Some foo
        | Foo303.Bar -> None
