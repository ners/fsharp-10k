namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6660 =
    | Foo of Foo6659
    | Bar

[<RequireQualifiedAccess>]
module Foo6660 =
    let foo: Foo6660 = Foo6660.Foo Foo6659.foo

    let tryGetFoo (foo: Foo6660) : Foo6659 option =
        match foo with
        | Foo6660.Foo foo -> Some foo
        | Foo6660.Bar -> None
