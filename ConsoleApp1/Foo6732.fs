namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6732 =
    | Foo of Foo6731
    | Bar

[<RequireQualifiedAccess>]
module Foo6732 =
    let foo: Foo6732 = Foo6732.Foo Foo6731.foo

    let tryGetFoo (foo: Foo6732) : Foo6731 option =
        match foo with
        | Foo6732.Foo foo -> Some foo
        | Foo6732.Bar -> None
