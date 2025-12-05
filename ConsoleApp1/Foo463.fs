namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo463 =
    | Foo of Foo462
    | Bar

[<RequireQualifiedAccess>]
module Foo463 =
    let foo: Foo463 = Foo463.Foo Foo462.foo

    let tryGetFoo (foo: Foo463) : Foo462 option =
        match foo with
        | Foo463.Foo foo -> Some foo
        | Foo463.Bar -> None
