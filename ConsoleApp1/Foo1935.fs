namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1935 =
    | Foo of Foo1934
    | Bar

[<RequireQualifiedAccess>]
module Foo1935 =
    let foo: Foo1935 = Foo1935.Foo Foo1934.foo

    let tryGetFoo (foo: Foo1935) : Foo1934 option =
        match foo with
        | Foo1935.Foo foo -> Some foo
        | Foo1935.Bar -> None
