namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3620 =
    | Foo of Foo3619
    | Bar

[<RequireQualifiedAccess>]
module Foo3620 =
    let foo: Foo3620 = Foo3620.Foo Foo3619.foo

    let tryGetFoo (foo: Foo3620) : Foo3619 option =
        match foo with
        | Foo3620.Foo foo -> Some foo
        | Foo3620.Bar -> None
