namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8367 =
    | Foo of Foo8366
    | Bar

[<RequireQualifiedAccess>]
module Foo8367 =
    let foo: Foo8367 = Foo8367.Foo Foo8366.foo

    let tryGetFoo (foo: Foo8367) : Foo8366 option =
        match foo with
        | Foo8367.Foo foo -> Some foo
        | Foo8367.Bar -> None
