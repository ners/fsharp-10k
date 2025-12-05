namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9871 =
    | Foo of Foo9870
    | Bar

[<RequireQualifiedAccess>]
module Foo9871 =
    let foo: Foo9871 = Foo9871.Foo Foo9870.foo

    let tryGetFoo (foo: Foo9871) : Foo9870 option =
        match foo with
        | Foo9871.Foo foo -> Some foo
        | Foo9871.Bar -> None
