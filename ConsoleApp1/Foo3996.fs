namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3996 =
    | Foo of Foo3995
    | Bar

[<RequireQualifiedAccess>]
module Foo3996 =
    let foo: Foo3996 = Foo3996.Foo Foo3995.foo

    let tryGetFoo (foo: Foo3996) : Foo3995 option =
        match foo with
        | Foo3996.Foo foo -> Some foo
        | Foo3996.Bar -> None
