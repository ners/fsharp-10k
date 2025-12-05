namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2845 =
    | Foo of Foo2844
    | Bar

[<RequireQualifiedAccess>]
module Foo2845 =
    let foo: Foo2845 = Foo2845.Foo Foo2844.foo

    let tryGetFoo (foo: Foo2845) : Foo2844 option =
        match foo with
        | Foo2845.Foo foo -> Some foo
        | Foo2845.Bar -> None
