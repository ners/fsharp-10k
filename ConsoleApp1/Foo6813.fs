namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6813 =
    | Foo of Foo6812
    | Bar

[<RequireQualifiedAccess>]
module Foo6813 =
    let foo: Foo6813 = Foo6813.Foo Foo6812.foo

    let tryGetFoo (foo: Foo6813) : Foo6812 option =
        match foo with
        | Foo6813.Foo foo -> Some foo
        | Foo6813.Bar -> None
