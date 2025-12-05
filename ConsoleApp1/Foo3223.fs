namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3223 =
    | Foo of Foo3222
    | Bar

[<RequireQualifiedAccess>]
module Foo3223 =
    let foo: Foo3223 = Foo3223.Foo Foo3222.foo

    let tryGetFoo (foo: Foo3223) : Foo3222 option =
        match foo with
        | Foo3223.Foo foo -> Some foo
        | Foo3223.Bar -> None
