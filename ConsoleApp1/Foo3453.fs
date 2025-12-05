namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3453 =
    | Foo of Foo3452
    | Bar

[<RequireQualifiedAccess>]
module Foo3453 =
    let foo: Foo3453 = Foo3453.Foo Foo3452.foo

    let tryGetFoo (foo: Foo3453) : Foo3452 option =
        match foo with
        | Foo3453.Foo foo -> Some foo
        | Foo3453.Bar -> None
