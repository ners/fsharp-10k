namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo701 =
    | Foo of Foo700
    | Bar

[<RequireQualifiedAccess>]
module Foo701 =
    let foo: Foo701 = Foo701.Foo Foo700.foo

    let tryGetFoo (foo: Foo701) : Foo700 option =
        match foo with
        | Foo701.Foo foo -> Some foo
        | Foo701.Bar -> None
