namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3970 =
    | Foo of Foo3969
    | Bar

[<RequireQualifiedAccess>]
module Foo3970 =
    let foo: Foo3970 = Foo3970.Foo Foo3969.foo

    let tryGetFoo (foo: Foo3970) : Foo3969 option =
        match foo with
        | Foo3970.Foo foo -> Some foo
        | Foo3970.Bar -> None
