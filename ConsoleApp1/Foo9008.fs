namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9008 =
    | Foo of Foo9007
    | Bar

[<RequireQualifiedAccess>]
module Foo9008 =
    let foo: Foo9008 = Foo9008.Foo Foo9007.foo

    let tryGetFoo (foo: Foo9008) : Foo9007 option =
        match foo with
        | Foo9008.Foo foo -> Some foo
        | Foo9008.Bar -> None
