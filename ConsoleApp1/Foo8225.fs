namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8225 =
    | Foo of Foo8224
    | Bar

[<RequireQualifiedAccess>]
module Foo8225 =
    let foo: Foo8225 = Foo8225.Foo Foo8224.foo

    let tryGetFoo (foo: Foo8225) : Foo8224 option =
        match foo with
        | Foo8225.Foo foo -> Some foo
        | Foo8225.Bar -> None
