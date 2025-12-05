namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3989 =
    | Foo of Foo3988
    | Bar

[<RequireQualifiedAccess>]
module Foo3989 =
    let foo: Foo3989 = Foo3989.Foo Foo3988.foo

    let tryGetFoo (foo: Foo3989) : Foo3988 option =
        match foo with
        | Foo3989.Foo foo -> Some foo
        | Foo3989.Bar -> None
