namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8797 =
    | Foo of Foo8796
    | Bar

[<RequireQualifiedAccess>]
module Foo8797 =
    let foo: Foo8797 = Foo8797.Foo Foo8796.foo

    let tryGetFoo (foo: Foo8797) : Foo8796 option =
        match foo with
        | Foo8797.Foo foo -> Some foo
        | Foo8797.Bar -> None
