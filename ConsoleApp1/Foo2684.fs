namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2684 =
    | Foo of Foo2683
    | Bar

[<RequireQualifiedAccess>]
module Foo2684 =
    let foo: Foo2684 = Foo2684.Foo Foo2683.foo

    let tryGetFoo (foo: Foo2684) : Foo2683 option =
        match foo with
        | Foo2684.Foo foo -> Some foo
        | Foo2684.Bar -> None
