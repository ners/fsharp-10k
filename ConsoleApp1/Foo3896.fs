namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3896 =
    | Foo of Foo3895
    | Bar

[<RequireQualifiedAccess>]
module Foo3896 =
    let foo: Foo3896 = Foo3896.Foo Foo3895.foo

    let tryGetFoo (foo: Foo3896) : Foo3895 option =
        match foo with
        | Foo3896.Foo foo -> Some foo
        | Foo3896.Bar -> None
