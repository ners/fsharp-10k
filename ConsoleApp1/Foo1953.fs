namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1953 =
    | Foo of Foo1952
    | Bar

[<RequireQualifiedAccess>]
module Foo1953 =
    let foo: Foo1953 = Foo1953.Foo Foo1952.foo

    let tryGetFoo (foo: Foo1953) : Foo1952 option =
        match foo with
        | Foo1953.Foo foo -> Some foo
        | Foo1953.Bar -> None
