namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo388 =
    | Foo of Foo387
    | Bar

[<RequireQualifiedAccess>]
module Foo388 =
    let foo: Foo388 = Foo388.Foo Foo387.foo

    let tryGetFoo (foo: Foo388) : Foo387 option =
        match foo with
        | Foo388.Foo foo -> Some foo
        | Foo388.Bar -> None
