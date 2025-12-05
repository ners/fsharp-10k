namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6398 =
    | Foo of Foo6397
    | Bar

[<RequireQualifiedAccess>]
module Foo6398 =
    let foo: Foo6398 = Foo6398.Foo Foo6397.foo

    let tryGetFoo (foo: Foo6398) : Foo6397 option =
        match foo with
        | Foo6398.Foo foo -> Some foo
        | Foo6398.Bar -> None
