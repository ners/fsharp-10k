namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3456 =
    | Foo of Foo3455
    | Bar

[<RequireQualifiedAccess>]
module Foo3456 =
    let foo: Foo3456 = Foo3456.Foo Foo3455.foo

    let tryGetFoo (foo: Foo3456) : Foo3455 option =
        match foo with
        | Foo3456.Foo foo -> Some foo
        | Foo3456.Bar -> None
