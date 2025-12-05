namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6323 =
    | Foo of Foo6322
    | Bar

[<RequireQualifiedAccess>]
module Foo6323 =
    let foo: Foo6323 = Foo6323.Foo Foo6322.foo

    let tryGetFoo (foo: Foo6323) : Foo6322 option =
        match foo with
        | Foo6323.Foo foo -> Some foo
        | Foo6323.Bar -> None
