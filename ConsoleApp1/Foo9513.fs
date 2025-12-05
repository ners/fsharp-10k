namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9513 =
    | Foo of Foo9512
    | Bar

[<RequireQualifiedAccess>]
module Foo9513 =
    let foo: Foo9513 = Foo9513.Foo Foo9512.foo

    let tryGetFoo (foo: Foo9513) : Foo9512 option =
        match foo with
        | Foo9513.Foo foo -> Some foo
        | Foo9513.Bar -> None
