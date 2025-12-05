namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2834 =
    | Foo of Foo2833
    | Bar

[<RequireQualifiedAccess>]
module Foo2834 =
    let foo: Foo2834 = Foo2834.Foo Foo2833.foo

    let tryGetFoo (foo: Foo2834) : Foo2833 option =
        match foo with
        | Foo2834.Foo foo -> Some foo
        | Foo2834.Bar -> None
