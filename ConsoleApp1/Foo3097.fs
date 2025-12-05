namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3097 =
    | Foo of Foo3096
    | Bar

[<RequireQualifiedAccess>]
module Foo3097 =
    let foo: Foo3097 = Foo3097.Foo Foo3096.foo

    let tryGetFoo (foo: Foo3097) : Foo3096 option =
        match foo with
        | Foo3097.Foo foo -> Some foo
        | Foo3097.Bar -> None
