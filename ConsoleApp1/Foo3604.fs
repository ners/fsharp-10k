namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3604 =
    | Foo of Foo3603
    | Bar

[<RequireQualifiedAccess>]
module Foo3604 =
    let foo: Foo3604 = Foo3604.Foo Foo3603.foo

    let tryGetFoo (foo: Foo3604) : Foo3603 option =
        match foo with
        | Foo3604.Foo foo -> Some foo
        | Foo3604.Bar -> None
