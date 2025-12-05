namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2792 =
    | Foo of Foo2791
    | Bar

[<RequireQualifiedAccess>]
module Foo2792 =
    let foo: Foo2792 = Foo2792.Foo Foo2791.foo

    let tryGetFoo (foo: Foo2792) : Foo2791 option =
        match foo with
        | Foo2792.Foo foo -> Some foo
        | Foo2792.Bar -> None
