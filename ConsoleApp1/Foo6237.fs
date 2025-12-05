namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6237 =
    | Foo of Foo6236
    | Bar

[<RequireQualifiedAccess>]
module Foo6237 =
    let foo: Foo6237 = Foo6237.Foo Foo6236.foo

    let tryGetFoo (foo: Foo6237) : Foo6236 option =
        match foo with
        | Foo6237.Foo foo -> Some foo
        | Foo6237.Bar -> None
