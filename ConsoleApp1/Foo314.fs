namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo314 =
    | Foo of Foo313
    | Bar

[<RequireQualifiedAccess>]
module Foo314 =
    let foo: Foo314 = Foo314.Foo Foo313.foo

    let tryGetFoo (foo: Foo314) : Foo313 option =
        match foo with
        | Foo314.Foo foo -> Some foo
        | Foo314.Bar -> None
