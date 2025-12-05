namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2213 =
    | Foo of Foo2212
    | Bar

[<RequireQualifiedAccess>]
module Foo2213 =
    let foo: Foo2213 = Foo2213.Foo Foo2212.foo

    let tryGetFoo (foo: Foo2213) : Foo2212 option =
        match foo with
        | Foo2213.Foo foo -> Some foo
        | Foo2213.Bar -> None
