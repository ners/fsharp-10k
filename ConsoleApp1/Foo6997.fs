namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6997 =
    | Foo of Foo6996
    | Bar

[<RequireQualifiedAccess>]
module Foo6997 =
    let foo: Foo6997 = Foo6997.Foo Foo6996.foo

    let tryGetFoo (foo: Foo6997) : Foo6996 option =
        match foo with
        | Foo6997.Foo foo -> Some foo
        | Foo6997.Bar -> None
