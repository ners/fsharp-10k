namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3721 =
    | Foo of Foo3720
    | Bar

[<RequireQualifiedAccess>]
module Foo3721 =
    let foo: Foo3721 = Foo3721.Foo Foo3720.foo

    let tryGetFoo (foo: Foo3721) : Foo3720 option =
        match foo with
        | Foo3721.Foo foo -> Some foo
        | Foo3721.Bar -> None
