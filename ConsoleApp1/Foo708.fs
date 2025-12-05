namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo708 =
    | Foo of Foo707
    | Bar

[<RequireQualifiedAccess>]
module Foo708 =
    let foo: Foo708 = Foo708.Foo Foo707.foo

    let tryGetFoo (foo: Foo708) : Foo707 option =
        match foo with
        | Foo708.Foo foo -> Some foo
        | Foo708.Bar -> None
