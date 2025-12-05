namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3706 =
    | Foo of Foo3705
    | Bar

[<RequireQualifiedAccess>]
module Foo3706 =
    let foo: Foo3706 = Foo3706.Foo Foo3705.foo

    let tryGetFoo (foo: Foo3706) : Foo3705 option =
        match foo with
        | Foo3706.Foo foo -> Some foo
        | Foo3706.Bar -> None
