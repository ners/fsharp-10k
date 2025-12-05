namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6284 =
    | Foo of Foo6283
    | Bar

[<RequireQualifiedAccess>]
module Foo6284 =
    let foo: Foo6284 = Foo6284.Foo Foo6283.foo

    let tryGetFoo (foo: Foo6284) : Foo6283 option =
        match foo with
        | Foo6284.Foo foo -> Some foo
        | Foo6284.Bar -> None
