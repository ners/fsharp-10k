namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2214 =
    | Foo of Foo2213
    | Bar

[<RequireQualifiedAccess>]
module Foo2214 =
    let foo: Foo2214 = Foo2214.Foo Foo2213.foo

    let tryGetFoo (foo: Foo2214) : Foo2213 option =
        match foo with
        | Foo2214.Foo foo -> Some foo
        | Foo2214.Bar -> None
