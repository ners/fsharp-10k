namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3408 =
    | Foo of Foo3407
    | Bar

[<RequireQualifiedAccess>]
module Foo3408 =
    let foo: Foo3408 = Foo3408.Foo Foo3407.foo

    let tryGetFoo (foo: Foo3408) : Foo3407 option =
        match foo with
        | Foo3408.Foo foo -> Some foo
        | Foo3408.Bar -> None
