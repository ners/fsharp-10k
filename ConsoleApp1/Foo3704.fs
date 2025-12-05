namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3704 =
    | Foo of Foo3703
    | Bar

[<RequireQualifiedAccess>]
module Foo3704 =
    let foo: Foo3704 = Foo3704.Foo Foo3703.foo

    let tryGetFoo (foo: Foo3704) : Foo3703 option =
        match foo with
        | Foo3704.Foo foo -> Some foo
        | Foo3704.Bar -> None
