namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3363 =
    | Foo of Foo3362
    | Bar

[<RequireQualifiedAccess>]
module Foo3363 =
    let foo: Foo3363 = Foo3363.Foo Foo3362.foo

    let tryGetFoo (foo: Foo3363) : Foo3362 option =
        match foo with
        | Foo3363.Foo foo -> Some foo
        | Foo3363.Bar -> None
