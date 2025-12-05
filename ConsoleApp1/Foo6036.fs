namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6036 =
    | Foo of Foo6035
    | Bar

[<RequireQualifiedAccess>]
module Foo6036 =
    let foo: Foo6036 = Foo6036.Foo Foo6035.foo

    let tryGetFoo (foo: Foo6036) : Foo6035 option =
        match foo with
        | Foo6036.Foo foo -> Some foo
        | Foo6036.Bar -> None
