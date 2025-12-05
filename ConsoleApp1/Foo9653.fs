namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9653 =
    | Foo of Foo9652
    | Bar

[<RequireQualifiedAccess>]
module Foo9653 =
    let foo: Foo9653 = Foo9653.Foo Foo9652.foo

    let tryGetFoo (foo: Foo9653) : Foo9652 option =
        match foo with
        | Foo9653.Foo foo -> Some foo
        | Foo9653.Bar -> None
