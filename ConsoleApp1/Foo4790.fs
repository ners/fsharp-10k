namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4790 =
    | Foo of Foo4789
    | Bar

[<RequireQualifiedAccess>]
module Foo4790 =
    let foo: Foo4790 = Foo4790.Foo Foo4789.foo

    let tryGetFoo (foo: Foo4790) : Foo4789 option =
        match foo with
        | Foo4790.Foo foo -> Some foo
        | Foo4790.Bar -> None
