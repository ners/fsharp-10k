namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9645 =
    | Foo of Foo9644
    | Bar

[<RequireQualifiedAccess>]
module Foo9645 =
    let foo: Foo9645 = Foo9645.Foo Foo9644.foo

    let tryGetFoo (foo: Foo9645) : Foo9644 option =
        match foo with
        | Foo9645.Foo foo -> Some foo
        | Foo9645.Bar -> None
