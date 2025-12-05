namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2683 =
    | Foo of Foo2682
    | Bar

[<RequireQualifiedAccess>]
module Foo2683 =
    let foo: Foo2683 = Foo2683.Foo Foo2682.foo

    let tryGetFoo (foo: Foo2683) : Foo2682 option =
        match foo with
        | Foo2683.Foo foo -> Some foo
        | Foo2683.Bar -> None
