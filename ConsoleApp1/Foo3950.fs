namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3950 =
    | Foo of Foo3949
    | Bar

[<RequireQualifiedAccess>]
module Foo3950 =
    let foo: Foo3950 = Foo3950.Foo Foo3949.foo

    let tryGetFoo (foo: Foo3950) : Foo3949 option =
        match foo with
        | Foo3950.Foo foo -> Some foo
        | Foo3950.Bar -> None
