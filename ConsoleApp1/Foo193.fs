namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo193 =
    | Foo of Foo192
    | Bar

[<RequireQualifiedAccess>]
module Foo193 =
    let foo: Foo193 = Foo193.Foo Foo192.foo

    let tryGetFoo (foo: Foo193) : Foo192 option =
        match foo with
        | Foo193.Foo foo -> Some foo
        | Foo193.Bar -> None
