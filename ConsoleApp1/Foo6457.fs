namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6457 =
    | Foo of Foo6456
    | Bar

[<RequireQualifiedAccess>]
module Foo6457 =
    let foo: Foo6457 = Foo6457.Foo Foo6456.foo

    let tryGetFoo (foo: Foo6457) : Foo6456 option =
        match foo with
        | Foo6457.Foo foo -> Some foo
        | Foo6457.Bar -> None
