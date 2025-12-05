namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2806 =
    | Foo of Foo2805
    | Bar

[<RequireQualifiedAccess>]
module Foo2806 =
    let foo: Foo2806 = Foo2806.Foo Foo2805.foo

    let tryGetFoo (foo: Foo2806) : Foo2805 option =
        match foo with
        | Foo2806.Foo foo -> Some foo
        | Foo2806.Bar -> None
