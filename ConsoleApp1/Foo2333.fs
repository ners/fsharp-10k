namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2333 =
    | Foo of Foo2332
    | Bar

[<RequireQualifiedAccess>]
module Foo2333 =
    let foo: Foo2333 = Foo2333.Foo Foo2332.foo

    let tryGetFoo (foo: Foo2333) : Foo2332 option =
        match foo with
        | Foo2333.Foo foo -> Some foo
        | Foo2333.Bar -> None
