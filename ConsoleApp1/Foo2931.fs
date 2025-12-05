namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2931 =
    | Foo of Foo2930
    | Bar

[<RequireQualifiedAccess>]
module Foo2931 =
    let foo: Foo2931 = Foo2931.Foo Foo2930.foo

    let tryGetFoo (foo: Foo2931) : Foo2930 option =
        match foo with
        | Foo2931.Foo foo -> Some foo
        | Foo2931.Bar -> None
