namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6200 =
    | Foo of Foo6199
    | Bar

[<RequireQualifiedAccess>]
module Foo6200 =
    let foo: Foo6200 = Foo6200.Foo Foo6199.foo

    let tryGetFoo (foo: Foo6200) : Foo6199 option =
        match foo with
        | Foo6200.Foo foo -> Some foo
        | Foo6200.Bar -> None
