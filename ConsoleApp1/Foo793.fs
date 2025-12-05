namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo793 =
    | Foo of Foo792
    | Bar

[<RequireQualifiedAccess>]
module Foo793 =
    let foo: Foo793 = Foo793.Foo Foo792.foo

    let tryGetFoo (foo: Foo793) : Foo792 option =
        match foo with
        | Foo793.Foo foo -> Some foo
        | Foo793.Bar -> None
