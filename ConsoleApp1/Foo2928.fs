namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2928 =
    | Foo of Foo2927
    | Bar

[<RequireQualifiedAccess>]
module Foo2928 =
    let foo: Foo2928 = Foo2928.Foo Foo2927.foo

    let tryGetFoo (foo: Foo2928) : Foo2927 option =
        match foo with
        | Foo2928.Foo foo -> Some foo
        | Foo2928.Bar -> None
