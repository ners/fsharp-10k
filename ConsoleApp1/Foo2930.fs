namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2930 =
    | Foo of Foo2929
    | Bar

[<RequireQualifiedAccess>]
module Foo2930 =
    let foo: Foo2930 = Foo2930.Foo Foo2929.foo

    let tryGetFoo (foo: Foo2930) : Foo2929 option =
        match foo with
        | Foo2930.Foo foo -> Some foo
        | Foo2930.Bar -> None
