namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3005 =
    | Foo of Foo3004
    | Bar

[<RequireQualifiedAccess>]
module Foo3005 =
    let foo: Foo3005 = Foo3005.Foo Foo3004.foo

    let tryGetFoo (foo: Foo3005) : Foo3004 option =
        match foo with
        | Foo3005.Foo foo -> Some foo
        | Foo3005.Bar -> None
