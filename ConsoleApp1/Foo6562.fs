namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6562 =
    | Foo of Foo6561
    | Bar

[<RequireQualifiedAccess>]
module Foo6562 =
    let foo: Foo6562 = Foo6562.Foo Foo6561.foo

    let tryGetFoo (foo: Foo6562) : Foo6561 option =
        match foo with
        | Foo6562.Foo foo -> Some foo
        | Foo6562.Bar -> None
