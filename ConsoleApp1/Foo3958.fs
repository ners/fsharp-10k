namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3958 =
    | Foo of Foo3957
    | Bar

[<RequireQualifiedAccess>]
module Foo3958 =
    let foo: Foo3958 = Foo3958.Foo Foo3957.foo

    let tryGetFoo (foo: Foo3958) : Foo3957 option =
        match foo with
        | Foo3958.Foo foo -> Some foo
        | Foo3958.Bar -> None
