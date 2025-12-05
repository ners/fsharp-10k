namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6298 =
    | Foo of Foo6297
    | Bar

[<RequireQualifiedAccess>]
module Foo6298 =
    let foo: Foo6298 = Foo6298.Foo Foo6297.foo

    let tryGetFoo (foo: Foo6298) : Foo6297 option =
        match foo with
        | Foo6298.Foo foo -> Some foo
        | Foo6298.Bar -> None
