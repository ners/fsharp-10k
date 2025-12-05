namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2154 =
    | Foo of Foo2153
    | Bar

[<RequireQualifiedAccess>]
module Foo2154 =
    let foo: Foo2154 = Foo2154.Foo Foo2153.foo

    let tryGetFoo (foo: Foo2154) : Foo2153 option =
        match foo with
        | Foo2154.Foo foo -> Some foo
        | Foo2154.Bar -> None
