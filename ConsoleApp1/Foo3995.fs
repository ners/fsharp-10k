namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3995 =
    | Foo of Foo3994
    | Bar

[<RequireQualifiedAccess>]
module Foo3995 =
    let foo: Foo3995 = Foo3995.Foo Foo3994.foo

    let tryGetFoo (foo: Foo3995) : Foo3994 option =
        match foo with
        | Foo3995.Foo foo -> Some foo
        | Foo3995.Bar -> None
