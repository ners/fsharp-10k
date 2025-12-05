namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3586 =
    | Foo of Foo3585
    | Bar

[<RequireQualifiedAccess>]
module Foo3586 =
    let foo: Foo3586 = Foo3586.Foo Foo3585.foo

    let tryGetFoo (foo: Foo3586) : Foo3585 option =
        match foo with
        | Foo3586.Foo foo -> Some foo
        | Foo3586.Bar -> None
