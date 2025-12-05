namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1408 =
    | Foo of Foo1407
    | Bar

[<RequireQualifiedAccess>]
module Foo1408 =
    let foo: Foo1408 = Foo1408.Foo Foo1407.foo

    let tryGetFoo (foo: Foo1408) : Foo1407 option =
        match foo with
        | Foo1408.Foo foo -> Some foo
        | Foo1408.Bar -> None
