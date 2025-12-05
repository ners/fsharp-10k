namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3454 =
    | Foo of Foo3453
    | Bar

[<RequireQualifiedAccess>]
module Foo3454 =
    let foo: Foo3454 = Foo3454.Foo Foo3453.foo

    let tryGetFoo (foo: Foo3454) : Foo3453 option =
        match foo with
        | Foo3454.Foo foo -> Some foo
        | Foo3454.Bar -> None
