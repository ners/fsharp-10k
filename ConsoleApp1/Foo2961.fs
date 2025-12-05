namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2961 =
    | Foo of Foo2960
    | Bar

[<RequireQualifiedAccess>]
module Foo2961 =
    let foo: Foo2961 = Foo2961.Foo Foo2960.foo

    let tryGetFoo (foo: Foo2961) : Foo2960 option =
        match foo with
        | Foo2961.Foo foo -> Some foo
        | Foo2961.Bar -> None
