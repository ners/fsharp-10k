namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9742 =
    | Foo of Foo9741
    | Bar

[<RequireQualifiedAccess>]
module Foo9742 =
    let foo: Foo9742 = Foo9742.Foo Foo9741.foo

    let tryGetFoo (foo: Foo9742) : Foo9741 option =
        match foo with
        | Foo9742.Foo foo -> Some foo
        | Foo9742.Bar -> None
