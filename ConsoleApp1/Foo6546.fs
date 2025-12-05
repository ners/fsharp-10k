namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6546 =
    | Foo of Foo6545
    | Bar

[<RequireQualifiedAccess>]
module Foo6546 =
    let foo: Foo6546 = Foo6546.Foo Foo6545.foo

    let tryGetFoo (foo: Foo6546) : Foo6545 option =
        match foo with
        | Foo6546.Foo foo -> Some foo
        | Foo6546.Bar -> None
