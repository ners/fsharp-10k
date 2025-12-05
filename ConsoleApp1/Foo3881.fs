namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3881 =
    | Foo of Foo3880
    | Bar

[<RequireQualifiedAccess>]
module Foo3881 =
    let foo: Foo3881 = Foo3881.Foo Foo3880.foo

    let tryGetFoo (foo: Foo3881) : Foo3880 option =
        match foo with
        | Foo3881.Foo foo -> Some foo
        | Foo3881.Bar -> None
