namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2155 =
    | Foo of Foo2154
    | Bar

[<RequireQualifiedAccess>]
module Foo2155 =
    let foo: Foo2155 = Foo2155.Foo Foo2154.foo

    let tryGetFoo (foo: Foo2155) : Foo2154 option =
        match foo with
        | Foo2155.Foo foo -> Some foo
        | Foo2155.Bar -> None
