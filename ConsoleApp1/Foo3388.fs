namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3388 =
    | Foo of Foo3387
    | Bar

[<RequireQualifiedAccess>]
module Foo3388 =
    let foo: Foo3388 = Foo3388.Foo Foo3387.foo

    let tryGetFoo (foo: Foo3388) : Foo3387 option =
        match foo with
        | Foo3388.Foo foo -> Some foo
        | Foo3388.Bar -> None
