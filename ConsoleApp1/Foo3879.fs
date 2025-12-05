namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3879 =
    | Foo of Foo3878
    | Bar

[<RequireQualifiedAccess>]
module Foo3879 =
    let foo: Foo3879 = Foo3879.Foo Foo3878.foo

    let tryGetFoo (foo: Foo3879) : Foo3878 option =
        match foo with
        | Foo3879.Foo foo -> Some foo
        | Foo3879.Bar -> None
