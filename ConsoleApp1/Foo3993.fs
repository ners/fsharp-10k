namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3993 =
    | Foo of Foo3992
    | Bar

[<RequireQualifiedAccess>]
module Foo3993 =
    let foo: Foo3993 = Foo3993.Foo Foo3992.foo

    let tryGetFoo (foo: Foo3993) : Foo3992 option =
        match foo with
        | Foo3993.Foo foo -> Some foo
        | Foo3993.Bar -> None
