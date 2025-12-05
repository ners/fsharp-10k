namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6352 =
    | Foo of Foo6351
    | Bar

[<RequireQualifiedAccess>]
module Foo6352 =
    let foo: Foo6352 = Foo6352.Foo Foo6351.foo

    let tryGetFoo (foo: Foo6352) : Foo6351 option =
        match foo with
        | Foo6352.Foo foo -> Some foo
        | Foo6352.Bar -> None
