namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6330 =
    | Foo of Foo6329
    | Bar

[<RequireQualifiedAccess>]
module Foo6330 =
    let foo: Foo6330 = Foo6330.Foo Foo6329.foo

    let tryGetFoo (foo: Foo6330) : Foo6329 option =
        match foo with
        | Foo6330.Foo foo -> Some foo
        | Foo6330.Bar -> None
