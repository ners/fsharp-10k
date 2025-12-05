namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9106 =
    | Foo of Foo9105
    | Bar

[<RequireQualifiedAccess>]
module Foo9106 =
    let foo: Foo9106 = Foo9106.Foo Foo9105.foo

    let tryGetFoo (foo: Foo9106) : Foo9105 option =
        match foo with
        | Foo9106.Foo foo -> Some foo
        | Foo9106.Bar -> None
