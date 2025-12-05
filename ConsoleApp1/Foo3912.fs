namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3912 =
    | Foo of Foo3911
    | Bar

[<RequireQualifiedAccess>]
module Foo3912 =
    let foo: Foo3912 = Foo3912.Foo Foo3911.foo

    let tryGetFoo (foo: Foo3912) : Foo3911 option =
        match foo with
        | Foo3912.Foo foo -> Some foo
        | Foo3912.Bar -> None
