namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9011 =
    | Foo of Foo9010
    | Bar

[<RequireQualifiedAccess>]
module Foo9011 =
    let foo: Foo9011 = Foo9011.Foo Foo9010.foo

    let tryGetFoo (foo: Foo9011) : Foo9010 option =
        match foo with
        | Foo9011.Foo foo -> Some foo
        | Foo9011.Bar -> None
