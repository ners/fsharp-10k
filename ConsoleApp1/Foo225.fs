namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo225 =
    | Foo of Foo224
    | Bar

[<RequireQualifiedAccess>]
module Foo225 =
    let foo: Foo225 = Foo225.Foo Foo224.foo

    let tryGetFoo (foo: Foo225) : Foo224 option =
        match foo with
        | Foo225.Foo foo -> Some foo
        | Foo225.Bar -> None
