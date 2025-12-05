namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6456 =
    | Foo of Foo6455
    | Bar

[<RequireQualifiedAccess>]
module Foo6456 =
    let foo: Foo6456 = Foo6456.Foo Foo6455.foo

    let tryGetFoo (foo: Foo6456) : Foo6455 option =
        match foo with
        | Foo6456.Foo foo -> Some foo
        | Foo6456.Bar -> None
