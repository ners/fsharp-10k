namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3799 =
    | Foo of Foo3798
    | Bar

[<RequireQualifiedAccess>]
module Foo3799 =
    let foo: Foo3799 = Foo3799.Foo Foo3798.foo

    let tryGetFoo (foo: Foo3799) : Foo3798 option =
        match foo with
        | Foo3799.Foo foo -> Some foo
        | Foo3799.Bar -> None
