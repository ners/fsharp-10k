namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6004 =
    | Foo of Foo6003
    | Bar

[<RequireQualifiedAccess>]
module Foo6004 =
    let foo: Foo6004 = Foo6004.Foo Foo6003.foo

    let tryGetFoo (foo: Foo6004) : Foo6003 option =
        match foo with
        | Foo6004.Foo foo -> Some foo
        | Foo6004.Bar -> None
