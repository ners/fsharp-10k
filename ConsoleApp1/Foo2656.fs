namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2656 =
    | Foo of Foo2655
    | Bar

[<RequireQualifiedAccess>]
module Foo2656 =
    let foo: Foo2656 = Foo2656.Foo Foo2655.foo

    let tryGetFoo (foo: Foo2656) : Foo2655 option =
        match foo with
        | Foo2656.Foo foo -> Some foo
        | Foo2656.Bar -> None
