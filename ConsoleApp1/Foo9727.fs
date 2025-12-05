namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9727 =
    | Foo of Foo9726
    | Bar

[<RequireQualifiedAccess>]
module Foo9727 =
    let foo: Foo9727 = Foo9727.Foo Foo9726.foo

    let tryGetFoo (foo: Foo9727) : Foo9726 option =
        match foo with
        | Foo9727.Foo foo -> Some foo
        | Foo9727.Bar -> None
