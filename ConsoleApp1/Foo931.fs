namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo931 =
    | Foo of Foo930
    | Bar

[<RequireQualifiedAccess>]
module Foo931 =
    let foo: Foo931 = Foo931.Foo Foo930.foo

    let tryGetFoo (foo: Foo931) : Foo930 option =
        match foo with
        | Foo931.Foo foo -> Some foo
        | Foo931.Bar -> None
