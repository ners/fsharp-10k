namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6592 =
    | Foo of Foo6591
    | Bar

[<RequireQualifiedAccess>]
module Foo6592 =
    let foo: Foo6592 = Foo6592.Foo Foo6591.foo

    let tryGetFoo (foo: Foo6592) : Foo6591 option =
        match foo with
        | Foo6592.Foo foo -> Some foo
        | Foo6592.Bar -> None
