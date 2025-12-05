namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6580 =
    | Foo of Foo6579
    | Bar

[<RequireQualifiedAccess>]
module Foo6580 =
    let foo: Foo6580 = Foo6580.Foo Foo6579.foo

    let tryGetFoo (foo: Foo6580) : Foo6579 option =
        match foo with
        | Foo6580.Foo foo -> Some foo
        | Foo6580.Bar -> None
