namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1952 =
    | Foo of Foo1951
    | Bar

[<RequireQualifiedAccess>]
module Foo1952 =
    let foo: Foo1952 = Foo1952.Foo Foo1951.foo

    let tryGetFoo (foo: Foo1952) : Foo1951 option =
        match foo with
        | Foo1952.Foo foo -> Some foo
        | Foo1952.Bar -> None
