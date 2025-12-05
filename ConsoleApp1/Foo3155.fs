namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3155 =
    | Foo of Foo3154
    | Bar

[<RequireQualifiedAccess>]
module Foo3155 =
    let foo: Foo3155 = Foo3155.Foo Foo3154.foo

    let tryGetFoo (foo: Foo3155) : Foo3154 option =
        match foo with
        | Foo3155.Foo foo -> Some foo
        | Foo3155.Bar -> None
