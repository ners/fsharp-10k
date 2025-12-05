namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2769 =
    | Foo of Foo2768
    | Bar

[<RequireQualifiedAccess>]
module Foo2769 =
    let foo: Foo2769 = Foo2769.Foo Foo2768.foo

    let tryGetFoo (foo: Foo2769) : Foo2768 option =
        match foo with
        | Foo2769.Foo foo -> Some foo
        | Foo2769.Bar -> None
