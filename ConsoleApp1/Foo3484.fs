namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3484 =
    | Foo of Foo3483
    | Bar

[<RequireQualifiedAccess>]
module Foo3484 =
    let foo: Foo3484 = Foo3484.Foo Foo3483.foo

    let tryGetFoo (foo: Foo3484) : Foo3483 option =
        match foo with
        | Foo3484.Foo foo -> Some foo
        | Foo3484.Bar -> None
