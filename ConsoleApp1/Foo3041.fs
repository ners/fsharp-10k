namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3041 =
    | Foo of Foo3040
    | Bar

[<RequireQualifiedAccess>]
module Foo3041 =
    let foo: Foo3041 = Foo3041.Foo Foo3040.foo

    let tryGetFoo (foo: Foo3041) : Foo3040 option =
        match foo with
        | Foo3041.Foo foo -> Some foo
        | Foo3041.Bar -> None
