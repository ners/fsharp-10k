namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2161 =
    | Foo of Foo2160
    | Bar

[<RequireQualifiedAccess>]
module Foo2161 =
    let foo: Foo2161 = Foo2161.Foo Foo2160.foo

    let tryGetFoo (foo: Foo2161) : Foo2160 option =
        match foo with
        | Foo2161.Foo foo -> Some foo
        | Foo2161.Bar -> None
