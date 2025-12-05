namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9646 =
    | Foo of Foo9645
    | Bar

[<RequireQualifiedAccess>]
module Foo9646 =
    let foo: Foo9646 = Foo9646.Foo Foo9645.foo

    let tryGetFoo (foo: Foo9646) : Foo9645 option =
        match foo with
        | Foo9646.Foo foo -> Some foo
        | Foo9646.Bar -> None
