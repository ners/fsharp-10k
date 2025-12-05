namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3106 =
    | Foo of Foo3105
    | Bar

[<RequireQualifiedAccess>]
module Foo3106 =
    let foo: Foo3106 = Foo3106.Foo Foo3105.foo

    let tryGetFoo (foo: Foo3106) : Foo3105 option =
        match foo with
        | Foo3106.Foo foo -> Some foo
        | Foo3106.Bar -> None
