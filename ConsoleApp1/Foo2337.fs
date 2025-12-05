namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2337 =
    | Foo of Foo2336
    | Bar

[<RequireQualifiedAccess>]
module Foo2337 =
    let foo: Foo2337 = Foo2337.Foo Foo2336.foo

    let tryGetFoo (foo: Foo2337) : Foo2336 option =
        match foo with
        | Foo2337.Foo foo -> Some foo
        | Foo2337.Bar -> None
