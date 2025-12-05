namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9654 =
    | Foo of Foo9653
    | Bar

[<RequireQualifiedAccess>]
module Foo9654 =
    let foo: Foo9654 = Foo9654.Foo Foo9653.foo

    let tryGetFoo (foo: Foo9654) : Foo9653 option =
        match foo with
        | Foo9654.Foo foo -> Some foo
        | Foo9654.Bar -> None
