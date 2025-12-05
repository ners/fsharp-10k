namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3838 =
    | Foo of Foo3837
    | Bar

[<RequireQualifiedAccess>]
module Foo3838 =
    let foo: Foo3838 = Foo3838.Foo Foo3837.foo

    let tryGetFoo (foo: Foo3838) : Foo3837 option =
        match foo with
        | Foo3838.Foo foo -> Some foo
        | Foo3838.Bar -> None
