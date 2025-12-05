namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2081 =
    | Foo of Foo2080
    | Bar

[<RequireQualifiedAccess>]
module Foo2081 =
    let foo: Foo2081 = Foo2081.Foo Foo2080.foo

    let tryGetFoo (foo: Foo2081) : Foo2080 option =
        match foo with
        | Foo2081.Foo foo -> Some foo
        | Foo2081.Bar -> None
