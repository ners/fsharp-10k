namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6309 =
    | Foo of Foo6308
    | Bar

[<RequireQualifiedAccess>]
module Foo6309 =
    let foo: Foo6309 = Foo6309.Foo Foo6308.foo

    let tryGetFoo (foo: Foo6309) : Foo6308 option =
        match foo with
        | Foo6309.Foo foo -> Some foo
        | Foo6309.Bar -> None
