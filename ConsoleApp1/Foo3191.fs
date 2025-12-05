namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3191 =
    | Foo of Foo3190
    | Bar

[<RequireQualifiedAccess>]
module Foo3191 =
    let foo: Foo3191 = Foo3191.Foo Foo3190.foo

    let tryGetFoo (foo: Foo3191) : Foo3190 option =
        match foo with
        | Foo3191.Foo foo -> Some foo
        | Foo3191.Bar -> None
