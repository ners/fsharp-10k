namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3116 =
    | Foo of Foo3115
    | Bar

[<RequireQualifiedAccess>]
module Foo3116 =
    let foo: Foo3116 = Foo3116.Foo Foo3115.foo

    let tryGetFoo (foo: Foo3116) : Foo3115 option =
        match foo with
        | Foo3116.Foo foo -> Some foo
        | Foo3116.Bar -> None
