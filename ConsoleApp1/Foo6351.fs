namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6351 =
    | Foo of Foo6350
    | Bar

[<RequireQualifiedAccess>]
module Foo6351 =
    let foo: Foo6351 = Foo6351.Foo Foo6350.foo

    let tryGetFoo (foo: Foo6351) : Foo6350 option =
        match foo with
        | Foo6351.Foo foo -> Some foo
        | Foo6351.Bar -> None
