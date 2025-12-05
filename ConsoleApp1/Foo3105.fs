namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3105 =
    | Foo of Foo3104
    | Bar

[<RequireQualifiedAccess>]
module Foo3105 =
    let foo: Foo3105 = Foo3105.Foo Foo3104.foo

    let tryGetFoo (foo: Foo3105) : Foo3104 option =
        match foo with
        | Foo3105.Foo foo -> Some foo
        | Foo3105.Bar -> None
