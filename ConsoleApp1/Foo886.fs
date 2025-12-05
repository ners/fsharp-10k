namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo886 =
    | Foo of Foo885
    | Bar

[<RequireQualifiedAccess>]
module Foo886 =
    let foo: Foo886 = Foo886.Foo Foo885.foo

    let tryGetFoo (foo: Foo886) : Foo885 option =
        match foo with
        | Foo886.Foo foo -> Some foo
        | Foo886.Bar -> None
