namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9081 =
    | Foo of Foo9080
    | Bar

[<RequireQualifiedAccess>]
module Foo9081 =
    let foo: Foo9081 = Foo9081.Foo Foo9080.foo

    let tryGetFoo (foo: Foo9081) : Foo9080 option =
        match foo with
        | Foo9081.Foo foo -> Some foo
        | Foo9081.Bar -> None
