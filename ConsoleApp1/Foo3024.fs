namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3024 =
    | Foo of Foo3023
    | Bar

[<RequireQualifiedAccess>]
module Foo3024 =
    let foo: Foo3024 = Foo3024.Foo Foo3023.foo

    let tryGetFoo (foo: Foo3024) : Foo3023 option =
        match foo with
        | Foo3024.Foo foo -> Some foo
        | Foo3024.Bar -> None
