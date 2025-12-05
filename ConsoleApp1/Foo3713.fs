namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3713 =
    | Foo of Foo3712
    | Bar

[<RequireQualifiedAccess>]
module Foo3713 =
    let foo: Foo3713 = Foo3713.Foo Foo3712.foo

    let tryGetFoo (foo: Foo3713) : Foo3712 option =
        match foo with
        | Foo3713.Foo foo -> Some foo
        | Foo3713.Bar -> None
