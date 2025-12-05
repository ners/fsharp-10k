namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo26 =
    | Foo of Foo25
    | Bar

[<RequireQualifiedAccess>]
module Foo26 =
    let foo: Foo26 = Foo26.Foo Foo25.foo

    let tryGetFoo (foo: Foo26) : Foo25 option =
        match foo with
        | Foo26.Foo foo -> Some foo
        | Foo26.Bar -> None
