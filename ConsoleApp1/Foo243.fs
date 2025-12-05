namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo243 =
    | Foo of Foo242
    | Bar

[<RequireQualifiedAccess>]
module Foo243 =
    let foo: Foo243 = Foo243.Foo Foo242.foo

    let tryGetFoo (foo: Foo243) : Foo242 option =
        match foo with
        | Foo243.Foo foo -> Some foo
        | Foo243.Bar -> None
