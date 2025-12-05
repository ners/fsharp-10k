namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2514 =
    | Foo of Foo2513
    | Bar

[<RequireQualifiedAccess>]
module Foo2514 =
    let foo: Foo2514 = Foo2514.Foo Foo2513.foo

    let tryGetFoo (foo: Foo2514) : Foo2513 option =
        match foo with
        | Foo2514.Foo foo -> Some foo
        | Foo2514.Bar -> None
