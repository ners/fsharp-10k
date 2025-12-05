namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3460 =
    | Foo of Foo3459
    | Bar

[<RequireQualifiedAccess>]
module Foo3460 =
    let foo: Foo3460 = Foo3460.Foo Foo3459.foo

    let tryGetFoo (foo: Foo3460) : Foo3459 option =
        match foo with
        | Foo3460.Foo foo -> Some foo
        | Foo3460.Bar -> None
