namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6283 =
    | Foo of Foo6282
    | Bar

[<RequireQualifiedAccess>]
module Foo6283 =
    let foo: Foo6283 = Foo6283.Foo Foo6282.foo

    let tryGetFoo (foo: Foo6283) : Foo6282 option =
        match foo with
        | Foo6283.Foo foo -> Some foo
        | Foo6283.Bar -> None
