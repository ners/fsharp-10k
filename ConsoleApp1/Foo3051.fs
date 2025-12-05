namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3051 =
    | Foo of Foo3050
    | Bar

[<RequireQualifiedAccess>]
module Foo3051 =
    let foo: Foo3051 = Foo3051.Foo Foo3050.foo

    let tryGetFoo (foo: Foo3051) : Foo3050 option =
        match foo with
        | Foo3051.Foo foo -> Some foo
        | Foo3051.Bar -> None
