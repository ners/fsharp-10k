namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo102 =
    | Foo of Foo101
    | Bar

[<RequireQualifiedAccess>]
module Foo102 =
    let foo: Foo102 = Foo102.Foo Foo101.foo

    let tryGetFoo (foo: Foo102) : Foo101 option =
        match foo with
        | Foo102.Foo foo -> Some foo
        | Foo102.Bar -> None
