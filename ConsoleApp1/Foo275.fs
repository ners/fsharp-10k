namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo275 =
    | Foo of Foo274
    | Bar

[<RequireQualifiedAccess>]
module Foo275 =
    let foo: Foo275 = Foo275.Foo Foo274.foo

    let tryGetFoo (foo: Foo275) : Foo274 option =
        match foo with
        | Foo275.Foo foo -> Some foo
        | Foo275.Bar -> None
