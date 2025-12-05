namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6382 =
    | Foo of Foo6381
    | Bar

[<RequireQualifiedAccess>]
module Foo6382 =
    let foo: Foo6382 = Foo6382.Foo Foo6381.foo

    let tryGetFoo (foo: Foo6382) : Foo6381 option =
        match foo with
        | Foo6382.Foo foo -> Some foo
        | Foo6382.Bar -> None
