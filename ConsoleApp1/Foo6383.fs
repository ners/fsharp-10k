namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6383 =
    | Foo of Foo6382
    | Bar

[<RequireQualifiedAccess>]
module Foo6383 =
    let foo: Foo6383 = Foo6383.Foo Foo6382.foo

    let tryGetFoo (foo: Foo6383) : Foo6382 option =
        match foo with
        | Foo6383.Foo foo -> Some foo
        | Foo6383.Bar -> None
