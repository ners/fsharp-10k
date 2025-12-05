namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1942 =
    | Foo of Foo1941
    | Bar

[<RequireQualifiedAccess>]
module Foo1942 =
    let foo: Foo1942 = Foo1942.Foo Foo1941.foo

    let tryGetFoo (foo: Foo1942) : Foo1941 option =
        match foo with
        | Foo1942.Foo foo -> Some foo
        | Foo1942.Bar -> None
