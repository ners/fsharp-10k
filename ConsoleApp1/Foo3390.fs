namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3390 =
    | Foo of Foo3389
    | Bar

[<RequireQualifiedAccess>]
module Foo3390 =
    let foo: Foo3390 = Foo3390.Foo Foo3389.foo

    let tryGetFoo (foo: Foo3390) : Foo3389 option =
        match foo with
        | Foo3390.Foo foo -> Some foo
        | Foo3390.Bar -> None
