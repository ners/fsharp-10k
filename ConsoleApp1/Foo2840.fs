namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2840 =
    | Foo of Foo2839
    | Bar

[<RequireQualifiedAccess>]
module Foo2840 =
    let foo: Foo2840 = Foo2840.Foo Foo2839.foo

    let tryGetFoo (foo: Foo2840) : Foo2839 option =
        match foo with
        | Foo2840.Foo foo -> Some foo
        | Foo2840.Bar -> None
