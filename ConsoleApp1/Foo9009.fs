namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9009 =
    | Foo of Foo9008
    | Bar

[<RequireQualifiedAccess>]
module Foo9009 =
    let foo: Foo9009 = Foo9009.Foo Foo9008.foo

    let tryGetFoo (foo: Foo9009) : Foo9008 option =
        match foo with
        | Foo9009.Foo foo -> Some foo
        | Foo9009.Bar -> None
