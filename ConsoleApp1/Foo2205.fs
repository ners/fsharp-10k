namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2205 =
    | Foo of Foo2204
    | Bar

[<RequireQualifiedAccess>]
module Foo2205 =
    let foo: Foo2205 = Foo2205.Foo Foo2204.foo

    let tryGetFoo (foo: Foo2205) : Foo2204 option =
        match foo with
        | Foo2205.Foo foo -> Some foo
        | Foo2205.Bar -> None
