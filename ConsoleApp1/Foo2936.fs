namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2936 =
    | Foo of Foo2935
    | Bar

[<RequireQualifiedAccess>]
module Foo2936 =
    let foo: Foo2936 = Foo2936.Foo Foo2935.foo

    let tryGetFoo (foo: Foo2936) : Foo2935 option =
        match foo with
        | Foo2936.Foo foo -> Some foo
        | Foo2936.Bar -> None
