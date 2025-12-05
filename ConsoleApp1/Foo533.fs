namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo533 =
    | Foo of Foo532
    | Bar

[<RequireQualifiedAccess>]
module Foo533 =
    let foo: Foo533 = Foo533.Foo Foo532.foo

    let tryGetFoo (foo: Foo533) : Foo532 option =
        match foo with
        | Foo533.Foo foo -> Some foo
        | Foo533.Bar -> None
