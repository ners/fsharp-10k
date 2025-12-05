namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3839 =
    | Foo of Foo3838
    | Bar

[<RequireQualifiedAccess>]
module Foo3839 =
    let foo: Foo3839 = Foo3839.Foo Foo3838.foo

    let tryGetFoo (foo: Foo3839) : Foo3838 option =
        match foo with
        | Foo3839.Foo foo -> Some foo
        | Foo3839.Bar -> None
