namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8934 =
    | Foo of Foo8933
    | Bar

[<RequireQualifiedAccess>]
module Foo8934 =
    let foo: Foo8934 = Foo8934.Foo Foo8933.foo

    let tryGetFoo (foo: Foo8934) : Foo8933 option =
        match foo with
        | Foo8934.Foo foo -> Some foo
        | Foo8934.Bar -> None
