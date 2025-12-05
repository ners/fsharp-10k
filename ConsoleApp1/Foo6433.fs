namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6433 =
    | Foo of Foo6432
    | Bar

[<RequireQualifiedAccess>]
module Foo6433 =
    let foo: Foo6433 = Foo6433.Foo Foo6432.foo

    let tryGetFoo (foo: Foo6433) : Foo6432 option =
        match foo with
        | Foo6433.Foo foo -> Some foo
        | Foo6433.Bar -> None
