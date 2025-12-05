namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3929 =
    | Foo of Foo3928
    | Bar

[<RequireQualifiedAccess>]
module Foo3929 =
    let foo: Foo3929 = Foo3929.Foo Foo3928.foo

    let tryGetFoo (foo: Foo3929) : Foo3928 option =
        match foo with
        | Foo3929.Foo foo -> Some foo
        | Foo3929.Bar -> None
