namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6482 =
    | Foo of Foo6481
    | Bar

[<RequireQualifiedAccess>]
module Foo6482 =
    let foo: Foo6482 = Foo6482.Foo Foo6481.foo

    let tryGetFoo (foo: Foo6482) : Foo6481 option =
        match foo with
        | Foo6482.Foo foo -> Some foo
        | Foo6482.Bar -> None
