namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9687 =
    | Foo of Foo9686
    | Bar

[<RequireQualifiedAccess>]
module Foo9687 =
    let foo: Foo9687 = Foo9687.Foo Foo9686.foo

    let tryGetFoo (foo: Foo9687) : Foo9686 option =
        match foo with
        | Foo9687.Foo foo -> Some foo
        | Foo9687.Bar -> None
