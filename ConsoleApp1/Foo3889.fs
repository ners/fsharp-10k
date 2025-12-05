namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3889 =
    | Foo of Foo3888
    | Bar

[<RequireQualifiedAccess>]
module Foo3889 =
    let foo: Foo3889 = Foo3889.Foo Foo3888.foo

    let tryGetFoo (foo: Foo3889) : Foo3888 option =
        match foo with
        | Foo3889.Foo foo -> Some foo
        | Foo3889.Bar -> None
