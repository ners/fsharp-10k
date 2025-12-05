namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2148 =
    | Foo of Foo2147
    | Bar

[<RequireQualifiedAccess>]
module Foo2148 =
    let foo: Foo2148 = Foo2148.Foo Foo2147.foo

    let tryGetFoo (foo: Foo2148) : Foo2147 option =
        match foo with
        | Foo2148.Foo foo -> Some foo
        | Foo2148.Bar -> None
