namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9533 =
    | Foo of Foo9532
    | Bar

[<RequireQualifiedAccess>]
module Foo9533 =
    let foo: Foo9533 = Foo9533.Foo Foo9532.foo

    let tryGetFoo (foo: Foo9533) : Foo9532 option =
        match foo with
        | Foo9533.Foo foo -> Some foo
        | Foo9533.Bar -> None
