namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2526 =
    | Foo of Foo2525
    | Bar

[<RequireQualifiedAccess>]
module Foo2526 =
    let foo: Foo2526 = Foo2526.Foo Foo2525.foo

    let tryGetFoo (foo: Foo2526) : Foo2525 option =
        match foo with
        | Foo2526.Foo foo -> Some foo
        | Foo2526.Bar -> None
