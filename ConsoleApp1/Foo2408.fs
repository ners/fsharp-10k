namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2408 =
    | Foo of Foo2407
    | Bar

[<RequireQualifiedAccess>]
module Foo2408 =
    let foo: Foo2408 = Foo2408.Foo Foo2407.foo

    let tryGetFoo (foo: Foo2408) : Foo2407 option =
        match foo with
        | Foo2408.Foo foo -> Some foo
        | Foo2408.Bar -> None
