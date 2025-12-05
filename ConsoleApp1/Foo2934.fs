namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2934 =
    | Foo of Foo2933
    | Bar

[<RequireQualifiedAccess>]
module Foo2934 =
    let foo: Foo2934 = Foo2934.Foo Foo2933.foo

    let tryGetFoo (foo: Foo2934) : Foo2933 option =
        match foo with
        | Foo2934.Foo foo -> Some foo
        | Foo2934.Bar -> None
