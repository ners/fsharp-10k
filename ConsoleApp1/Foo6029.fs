namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6029 =
    | Foo of Foo6028
    | Bar

[<RequireQualifiedAccess>]
module Foo6029 =
    let foo: Foo6029 = Foo6029.Foo Foo6028.foo

    let tryGetFoo (foo: Foo6029) : Foo6028 option =
        match foo with
        | Foo6029.Foo foo -> Some foo
        | Foo6029.Bar -> None
