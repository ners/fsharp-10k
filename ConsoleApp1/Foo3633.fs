namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3633 =
    | Foo of Foo3632
    | Bar

[<RequireQualifiedAccess>]
module Foo3633 =
    let foo: Foo3633 = Foo3633.Foo Foo3632.foo

    let tryGetFoo (foo: Foo3633) : Foo3632 option =
        match foo with
        | Foo3633.Foo foo -> Some foo
        | Foo3633.Bar -> None
