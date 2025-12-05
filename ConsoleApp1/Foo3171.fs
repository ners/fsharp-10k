namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3171 =
    | Foo of Foo3170
    | Bar

[<RequireQualifiedAccess>]
module Foo3171 =
    let foo: Foo3171 = Foo3171.Foo Foo3170.foo

    let tryGetFoo (foo: Foo3171) : Foo3170 option =
        match foo with
        | Foo3171.Foo foo -> Some foo
        | Foo3171.Bar -> None
