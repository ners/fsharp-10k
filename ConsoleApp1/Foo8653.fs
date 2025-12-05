namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8653 =
    | Foo of Foo8652
    | Bar

[<RequireQualifiedAccess>]
module Foo8653 =
    let foo: Foo8653 = Foo8653.Foo Foo8652.foo

    let tryGetFoo (foo: Foo8653) : Foo8652 option =
        match foo with
        | Foo8653.Foo foo -> Some foo
        | Foo8653.Bar -> None
