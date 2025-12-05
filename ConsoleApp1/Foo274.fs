namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo274 =
    | Foo of Foo273
    | Bar

[<RequireQualifiedAccess>]
module Foo274 =
    let foo: Foo274 = Foo274.Foo Foo273.foo

    let tryGetFoo (foo: Foo274) : Foo273 option =
        match foo with
        | Foo274.Foo foo -> Some foo
        | Foo274.Bar -> None
