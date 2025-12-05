namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2178 =
    | Foo of Foo2177
    | Bar

[<RequireQualifiedAccess>]
module Foo2178 =
    let foo: Foo2178 = Foo2178.Foo Foo2177.foo

    let tryGetFoo (foo: Foo2178) : Foo2177 option =
        match foo with
        | Foo2178.Foo foo -> Some foo
        | Foo2178.Bar -> None
