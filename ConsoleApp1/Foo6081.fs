namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6081 =
    | Foo of Foo6080
    | Bar

[<RequireQualifiedAccess>]
module Foo6081 =
    let foo: Foo6081 = Foo6081.Foo Foo6080.foo

    let tryGetFoo (foo: Foo6081) : Foo6080 option =
        match foo with
        | Foo6081.Foo foo -> Some foo
        | Foo6081.Bar -> None
