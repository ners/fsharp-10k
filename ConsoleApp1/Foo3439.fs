namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3439 =
    | Foo of Foo3438
    | Bar

[<RequireQualifiedAccess>]
module Foo3439 =
    let foo: Foo3439 = Foo3439.Foo Foo3438.foo

    let tryGetFoo (foo: Foo3439) : Foo3438 option =
        match foo with
        | Foo3439.Foo foo -> Some foo
        | Foo3439.Bar -> None
