namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6641 =
    | Foo of Foo6640
    | Bar

[<RequireQualifiedAccess>]
module Foo6641 =
    let foo: Foo6641 = Foo6641.Foo Foo6640.foo

    let tryGetFoo (foo: Foo6641) : Foo6640 option =
        match foo with
        | Foo6641.Foo foo -> Some foo
        | Foo6641.Bar -> None
