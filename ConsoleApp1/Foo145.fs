namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo145 =
    | Foo of Foo144
    | Bar

[<RequireQualifiedAccess>]
module Foo145 =
    let foo: Foo145 = Foo145.Foo Foo144.foo

    let tryGetFoo (foo: Foo145) : Foo144 option =
        match foo with
        | Foo145.Foo foo -> Some foo
        | Foo145.Bar -> None
