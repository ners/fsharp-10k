namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5249 =
    | Foo of Foo5248
    | Bar

[<RequireQualifiedAccess>]
module Foo5249 =
    let foo: Foo5249 = Foo5249.Foo Foo5248.foo

    let tryGetFoo (foo: Foo5249) : Foo5248 option =
        match foo with
        | Foo5249.Foo foo -> Some foo
        | Foo5249.Bar -> None
