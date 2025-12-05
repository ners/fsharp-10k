namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3913 =
    | Foo of Foo3912
    | Bar

[<RequireQualifiedAccess>]
module Foo3913 =
    let foo: Foo3913 = Foo3913.Foo Foo3912.foo

    let tryGetFoo (foo: Foo3913) : Foo3912 option =
        match foo with
        | Foo3913.Foo foo -> Some foo
        | Foo3913.Bar -> None
