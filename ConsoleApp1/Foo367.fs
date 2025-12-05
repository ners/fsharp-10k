namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo367 =
    | Foo of Foo366
    | Bar

[<RequireQualifiedAccess>]
module Foo367 =
    let foo: Foo367 = Foo367.Foo Foo366.foo

    let tryGetFoo (foo: Foo367) : Foo366 option =
        match foo with
        | Foo367.Foo foo -> Some foo
        | Foo367.Bar -> None
