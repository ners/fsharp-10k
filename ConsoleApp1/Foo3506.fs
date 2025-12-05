namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3506 =
    | Foo of Foo3505
    | Bar

[<RequireQualifiedAccess>]
module Foo3506 =
    let foo: Foo3506 = Foo3506.Foo Foo3505.foo

    let tryGetFoo (foo: Foo3506) : Foo3505 option =
        match foo with
        | Foo3506.Foo foo -> Some foo
        | Foo3506.Bar -> None
