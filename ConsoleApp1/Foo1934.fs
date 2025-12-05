namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1934 =
    | Foo of Foo1933
    | Bar

[<RequireQualifiedAccess>]
module Foo1934 =
    let foo: Foo1934 = Foo1934.Foo Foo1933.foo

    let tryGetFoo (foo: Foo1934) : Foo1933 option =
        match foo with
        | Foo1934.Foo foo -> Some foo
        | Foo1934.Bar -> None
