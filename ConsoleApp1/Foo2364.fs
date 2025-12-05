namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2364 =
    | Foo of Foo2363
    | Bar

[<RequireQualifiedAccess>]
module Foo2364 =
    let foo: Foo2364 = Foo2364.Foo Foo2363.foo

    let tryGetFoo (foo: Foo2364) : Foo2363 option =
        match foo with
        | Foo2364.Foo foo -> Some foo
        | Foo2364.Bar -> None
