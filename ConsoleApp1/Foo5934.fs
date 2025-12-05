namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5934 =
    | Foo of Foo5933
    | Bar

[<RequireQualifiedAccess>]
module Foo5934 =
    let foo: Foo5934 = Foo5934.Foo Foo5933.foo

    let tryGetFoo (foo: Foo5934) : Foo5933 option =
        match foo with
        | Foo5934.Foo foo -> Some foo
        | Foo5934.Bar -> None
