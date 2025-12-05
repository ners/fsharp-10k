namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3222 =
    | Foo of Foo3221
    | Bar

[<RequireQualifiedAccess>]
module Foo3222 =
    let foo: Foo3222 = Foo3222.Foo Foo3221.foo

    let tryGetFoo (foo: Foo3222) : Foo3221 option =
        match foo with
        | Foo3222.Foo foo -> Some foo
        | Foo3222.Bar -> None
