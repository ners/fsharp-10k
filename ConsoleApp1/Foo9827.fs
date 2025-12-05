namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9827 =
    | Foo of Foo9826
    | Bar

[<RequireQualifiedAccess>]
module Foo9827 =
    let foo: Foo9827 = Foo9827.Foo Foo9826.foo

    let tryGetFoo (foo: Foo9827) : Foo9826 option =
        match foo with
        | Foo9827.Foo foo -> Some foo
        | Foo9827.Bar -> None
