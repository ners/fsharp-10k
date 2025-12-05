namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6712 =
    | Foo of Foo6711
    | Bar

[<RequireQualifiedAccess>]
module Foo6712 =
    let foo: Foo6712 = Foo6712.Foo Foo6711.foo

    let tryGetFoo (foo: Foo6712) : Foo6711 option =
        match foo with
        | Foo6712.Foo foo -> Some foo
        | Foo6712.Bar -> None
