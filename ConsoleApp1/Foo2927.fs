namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2927 =
    | Foo of Foo2926
    | Bar

[<RequireQualifiedAccess>]
module Foo2927 =
    let foo: Foo2927 = Foo2927.Foo Foo2926.foo

    let tryGetFoo (foo: Foo2927) : Foo2926 option =
        match foo with
        | Foo2927.Foo foo -> Some foo
        | Foo2927.Bar -> None
