namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2179 =
    | Foo of Foo2178
    | Bar

[<RequireQualifiedAccess>]
module Foo2179 =
    let foo: Foo2179 = Foo2179.Foo Foo2178.foo

    let tryGetFoo (foo: Foo2179) : Foo2178 option =
        match foo with
        | Foo2179.Foo foo -> Some foo
        | Foo2179.Bar -> None
