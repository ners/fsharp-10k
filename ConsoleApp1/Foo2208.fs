namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2208 =
    | Foo of Foo2207
    | Bar

[<RequireQualifiedAccess>]
module Foo2208 =
    let foo: Foo2208 = Foo2208.Foo Foo2207.foo

    let tryGetFoo (foo: Foo2208) : Foo2207 option =
        match foo with
        | Foo2208.Foo foo -> Some foo
        | Foo2208.Bar -> None
