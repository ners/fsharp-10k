namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2372 =
    | Foo of Foo2371
    | Bar

[<RequireQualifiedAccess>]
module Foo2372 =
    let foo: Foo2372 = Foo2372.Foo Foo2371.foo

    let tryGetFoo (foo: Foo2372) : Foo2371 option =
        match foo with
        | Foo2372.Foo foo -> Some foo
        | Foo2372.Bar -> None
