namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6952 =
    | Foo of Foo6951
    | Bar

[<RequireQualifiedAccess>]
module Foo6952 =
    let foo: Foo6952 = Foo6952.Foo Foo6951.foo

    let tryGetFoo (foo: Foo6952) : Foo6951 option =
        match foo with
        | Foo6952.Foo foo -> Some foo
        | Foo6952.Bar -> None
