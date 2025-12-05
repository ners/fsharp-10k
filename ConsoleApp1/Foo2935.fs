namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2935 =
    | Foo of Foo2934
    | Bar

[<RequireQualifiedAccess>]
module Foo2935 =
    let foo: Foo2935 = Foo2935.Foo Foo2934.foo

    let tryGetFoo (foo: Foo2935) : Foo2934 option =
        match foo with
        | Foo2935.Foo foo -> Some foo
        | Foo2935.Bar -> None
