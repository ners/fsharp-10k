namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3060 =
    | Foo of Foo3059
    | Bar

[<RequireQualifiedAccess>]
module Foo3060 =
    let foo: Foo3060 = Foo3060.Foo Foo3059.foo

    let tryGetFoo (foo: Foo3060) : Foo3059 option =
        match foo with
        | Foo3060.Foo foo -> Some foo
        | Foo3060.Bar -> None
