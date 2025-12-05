namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9862 =
    | Foo of Foo9861
    | Bar

[<RequireQualifiedAccess>]
module Foo9862 =
    let foo: Foo9862 = Foo9862.Foo Foo9861.foo

    let tryGetFoo (foo: Foo9862) : Foo9861 option =
        match foo with
        | Foo9862.Foo foo -> Some foo
        | Foo9862.Bar -> None
