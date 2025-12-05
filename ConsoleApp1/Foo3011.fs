namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3011 =
    | Foo of Foo3010
    | Bar

[<RequireQualifiedAccess>]
module Foo3011 =
    let foo: Foo3011 = Foo3011.Foo Foo3010.foo

    let tryGetFoo (foo: Foo3011) : Foo3010 option =
        match foo with
        | Foo3011.Foo foo -> Some foo
        | Foo3011.Bar -> None
