namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6913 =
    | Foo of Foo6912
    | Bar

[<RequireQualifiedAccess>]
module Foo6913 =
    let foo: Foo6913 = Foo6913.Foo Foo6912.foo

    let tryGetFoo (foo: Foo6913) : Foo6912 option =
        match foo with
        | Foo6913.Foo foo -> Some foo
        | Foo6913.Bar -> None
