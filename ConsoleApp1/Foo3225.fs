namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3225 =
    | Foo of Foo3224
    | Bar

[<RequireQualifiedAccess>]
module Foo3225 =
    let foo: Foo3225 = Foo3225.Foo Foo3224.foo

    let tryGetFoo (foo: Foo3225) : Foo3224 option =
        match foo with
        | Foo3225.Foo foo -> Some foo
        | Foo3225.Bar -> None
