namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6572 =
    | Foo of Foo6571
    | Bar

[<RequireQualifiedAccess>]
module Foo6572 =
    let foo: Foo6572 = Foo6572.Foo Foo6571.foo

    let tryGetFoo (foo: Foo6572) : Foo6571 option =
        match foo with
        | Foo6572.Foo foo -> Some foo
        | Foo6572.Bar -> None
