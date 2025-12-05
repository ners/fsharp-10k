namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo257 =
    | Foo of Foo256
    | Bar

[<RequireQualifiedAccess>]
module Foo257 =
    let foo: Foo257 = Foo257.Foo Foo256.foo

    let tryGetFoo (foo: Foo257) : Foo256 option =
        match foo with
        | Foo257.Foo foo -> Some foo
        | Foo257.Bar -> None
