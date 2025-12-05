namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2206 =
    | Foo of Foo2205
    | Bar

[<RequireQualifiedAccess>]
module Foo2206 =
    let foo: Foo2206 = Foo2206.Foo Foo2205.foo

    let tryGetFoo (foo: Foo2206) : Foo2205 option =
        match foo with
        | Foo2206.Foo foo -> Some foo
        | Foo2206.Bar -> None
