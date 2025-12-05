namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3349 =
    | Foo of Foo3348
    | Bar

[<RequireQualifiedAccess>]
module Foo3349 =
    let foo: Foo3349 = Foo3349.Foo Foo3348.foo

    let tryGetFoo (foo: Foo3349) : Foo3348 option =
        match foo with
        | Foo3349.Foo foo -> Some foo
        | Foo3349.Bar -> None
