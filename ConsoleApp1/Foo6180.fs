namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6180 =
    | Foo of Foo6179
    | Bar

[<RequireQualifiedAccess>]
module Foo6180 =
    let foo: Foo6180 = Foo6180.Foo Foo6179.foo

    let tryGetFoo (foo: Foo6180) : Foo6179 option =
        match foo with
        | Foo6180.Foo foo -> Some foo
        | Foo6180.Bar -> None
