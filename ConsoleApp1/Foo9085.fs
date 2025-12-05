namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9085 =
    | Foo of Foo9084
    | Bar

[<RequireQualifiedAccess>]
module Foo9085 =
    let foo: Foo9085 = Foo9085.Foo Foo9084.foo

    let tryGetFoo (foo: Foo9085) : Foo9084 option =
        match foo with
        | Foo9085.Foo foo -> Some foo
        | Foo9085.Bar -> None
