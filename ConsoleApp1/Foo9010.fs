namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9010 =
    | Foo of Foo9009
    | Bar

[<RequireQualifiedAccess>]
module Foo9010 =
    let foo: Foo9010 = Foo9010.Foo Foo9009.foo

    let tryGetFoo (foo: Foo9010) : Foo9009 option =
        match foo with
        | Foo9010.Foo foo -> Some foo
        | Foo9010.Bar -> None
