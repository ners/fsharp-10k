namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8137 =
    | Foo of Foo8136
    | Bar

[<RequireQualifiedAccess>]
module Foo8137 =
    let foo: Foo8137 = Foo8137.Foo Foo8136.foo

    let tryGetFoo (foo: Foo8137) : Foo8136 option =
        match foo with
        | Foo8137.Foo foo -> Some foo
        | Foo8137.Bar -> None
