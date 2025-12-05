namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6368 =
    | Foo of Foo6367
    | Bar

[<RequireQualifiedAccess>]
module Foo6368 =
    let foo: Foo6368 = Foo6368.Foo Foo6367.foo

    let tryGetFoo (foo: Foo6368) : Foo6367 option =
        match foo with
        | Foo6368.Foo foo -> Some foo
        | Foo6368.Bar -> None
