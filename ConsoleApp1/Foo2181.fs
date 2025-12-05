namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2181 =
    | Foo of Foo2180
    | Bar

[<RequireQualifiedAccess>]
module Foo2181 =
    let foo: Foo2181 = Foo2181.Foo Foo2180.foo

    let tryGetFoo (foo: Foo2181) : Foo2180 option =
        match foo with
        | Foo2181.Foo foo -> Some foo
        | Foo2181.Bar -> None
