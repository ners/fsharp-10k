namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6030 =
    | Foo of Foo6029
    | Bar

[<RequireQualifiedAccess>]
module Foo6030 =
    let foo: Foo6030 = Foo6030.Foo Foo6029.foo

    let tryGetFoo (foo: Foo6030) : Foo6029 option =
        match foo with
        | Foo6030.Foo foo -> Some foo
        | Foo6030.Bar -> None
