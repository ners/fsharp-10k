namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3882 =
    | Foo of Foo3881
    | Bar

[<RequireQualifiedAccess>]
module Foo3882 =
    let foo: Foo3882 = Foo3882.Foo Foo3881.foo

    let tryGetFoo (foo: Foo3882) : Foo3881 option =
        match foo with
        | Foo3882.Foo foo -> Some foo
        | Foo3882.Bar -> None
