namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3897 =
    | Foo of Foo3896
    | Bar

[<RequireQualifiedAccess>]
module Foo3897 =
    let foo: Foo3897 = Foo3897.Foo Foo3896.foo

    let tryGetFoo (foo: Foo3897) : Foo3896 option =
        match foo with
        | Foo3897.Foo foo -> Some foo
        | Foo3897.Bar -> None
