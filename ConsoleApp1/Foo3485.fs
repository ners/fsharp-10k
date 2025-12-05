namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3485 =
    | Foo of Foo3484
    | Bar

[<RequireQualifiedAccess>]
module Foo3485 =
    let foo: Foo3485 = Foo3485.Foo Foo3484.foo

    let tryGetFoo (foo: Foo3485) : Foo3484 option =
        match foo with
        | Foo3485.Foo foo -> Some foo
        | Foo3485.Bar -> None
