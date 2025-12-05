namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3825 =
    | Foo of Foo3824
    | Bar

[<RequireQualifiedAccess>]
module Foo3825 =
    let foo: Foo3825 = Foo3825.Foo Foo3824.foo

    let tryGetFoo (foo: Foo3825) : Foo3824 option =
        match foo with
        | Foo3825.Foo foo -> Some foo
        | Foo3825.Bar -> None
