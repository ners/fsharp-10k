namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2432 =
    | Foo of Foo2431
    | Bar

[<RequireQualifiedAccess>]
module Foo2432 =
    let foo: Foo2432 = Foo2432.Foo Foo2431.foo

    let tryGetFoo (foo: Foo2432) : Foo2431 option =
        match foo with
        | Foo2432.Foo foo -> Some foo
        | Foo2432.Bar -> None
