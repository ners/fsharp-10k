namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo333 =
    | Foo of Foo332
    | Bar

[<RequireQualifiedAccess>]
module Foo333 =
    let foo: Foo333 = Foo333.Foo Foo332.foo

    let tryGetFoo (foo: Foo333) : Foo332 option =
        match foo with
        | Foo333.Foo foo -> Some foo
        | Foo333.Bar -> None
