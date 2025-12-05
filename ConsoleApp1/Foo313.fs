namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo313 =
    | Foo of Foo312
    | Bar

[<RequireQualifiedAccess>]
module Foo313 =
    let foo: Foo313 = Foo313.Foo Foo312.foo

    let tryGetFoo (foo: Foo313) : Foo312 option =
        match foo with
        | Foo313.Foo foo -> Some foo
        | Foo313.Bar -> None
