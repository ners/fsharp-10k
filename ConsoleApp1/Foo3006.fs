namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3006 =
    | Foo of Foo3005
    | Bar

[<RequireQualifiedAccess>]
module Foo3006 =
    let foo: Foo3006 = Foo3006.Foo Foo3005.foo

    let tryGetFoo (foo: Foo3006) : Foo3005 option =
        match foo with
        | Foo3006.Foo foo -> Some foo
        | Foo3006.Bar -> None
