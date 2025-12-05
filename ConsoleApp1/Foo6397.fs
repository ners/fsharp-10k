namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6397 =
    | Foo of Foo6396
    | Bar

[<RequireQualifiedAccess>]
module Foo6397 =
    let foo: Foo6397 = Foo6397.Foo Foo6396.foo

    let tryGetFoo (foo: Foo6397) : Foo6396 option =
        match foo with
        | Foo6397.Foo foo -> Some foo
        | Foo6397.Bar -> None
