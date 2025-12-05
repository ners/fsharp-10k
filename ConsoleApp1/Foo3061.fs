namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3061 =
    | Foo of Foo3060
    | Bar

[<RequireQualifiedAccess>]
module Foo3061 =
    let foo: Foo3061 = Foo3061.Foo Foo3060.foo

    let tryGetFoo (foo: Foo3061) : Foo3060 option =
        match foo with
        | Foo3061.Foo foo -> Some foo
        | Foo3061.Bar -> None
