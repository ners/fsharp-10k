namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1943 =
    | Foo of Foo1942
    | Bar

[<RequireQualifiedAccess>]
module Foo1943 =
    let foo: Foo1943 = Foo1943.Foo Foo1942.foo

    let tryGetFoo (foo: Foo1943) : Foo1942 option =
        match foo with
        | Foo1943.Foo foo -> Some foo
        | Foo1943.Bar -> None
