namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6485 =
    | Foo of Foo6484
    | Bar

[<RequireQualifiedAccess>]
module Foo6485 =
    let foo: Foo6485 = Foo6485.Foo Foo6484.foo

    let tryGetFoo (foo: Foo6485) : Foo6484 option =
        match foo with
        | Foo6485.Foo foo -> Some foo
        | Foo6485.Bar -> None
