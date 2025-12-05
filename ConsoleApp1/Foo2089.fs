namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2089 =
    | Foo of Foo2088
    | Bar

[<RequireQualifiedAccess>]
module Foo2089 =
    let foo: Foo2089 = Foo2089.Foo Foo2088.foo

    let tryGetFoo (foo: Foo2089) : Foo2088 option =
        match foo with
        | Foo2089.Foo foo -> Some foo
        | Foo2089.Bar -> None
