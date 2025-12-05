namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4249 =
    | Foo of Foo4248
    | Bar

[<RequireQualifiedAccess>]
module Foo4249 =
    let foo: Foo4249 = Foo4249.Foo Foo4248.foo

    let tryGetFoo (foo: Foo4249) : Foo4248 option =
        match foo with
        | Foo4249.Foo foo -> Some foo
        | Foo4249.Bar -> None
