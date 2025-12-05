namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1941 =
    | Foo of Foo1940
    | Bar

[<RequireQualifiedAccess>]
module Foo1941 =
    let foo: Foo1941 = Foo1941.Foo Foo1940.foo

    let tryGetFoo (foo: Foo1941) : Foo1940 option =
        match foo with
        | Foo1941.Foo foo -> Some foo
        | Foo1941.Bar -> None
