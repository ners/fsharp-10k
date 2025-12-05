namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2829 =
    | Foo of Foo2828
    | Bar

[<RequireQualifiedAccess>]
module Foo2829 =
    let foo: Foo2829 = Foo2829.Foo Foo2828.foo

    let tryGetFoo (foo: Foo2829) : Foo2828 option =
        match foo with
        | Foo2829.Foo foo -> Some foo
        | Foo2829.Bar -> None
