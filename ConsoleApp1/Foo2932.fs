namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2932 =
    | Foo of Foo2931
    | Bar

[<RequireQualifiedAccess>]
module Foo2932 =
    let foo: Foo2932 = Foo2932.Foo Foo2931.foo

    let tryGetFoo (foo: Foo2932) : Foo2931 option =
        match foo with
        | Foo2932.Foo foo -> Some foo
        | Foo2932.Bar -> None
