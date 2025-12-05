namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6349 =
    | Foo of Foo6348
    | Bar

[<RequireQualifiedAccess>]
module Foo6349 =
    let foo: Foo6349 = Foo6349.Foo Foo6348.foo

    let tryGetFoo (foo: Foo6349) : Foo6348 option =
        match foo with
        | Foo6349.Foo foo -> Some foo
        | Foo6349.Bar -> None
