namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6090 =
    | Foo of Foo6089
    | Bar

[<RequireQualifiedAccess>]
module Foo6090 =
    let foo: Foo6090 = Foo6090.Foo Foo6089.foo

    let tryGetFoo (foo: Foo6090) : Foo6089 option =
        match foo with
        | Foo6090.Foo foo -> Some foo
        | Foo6090.Bar -> None
