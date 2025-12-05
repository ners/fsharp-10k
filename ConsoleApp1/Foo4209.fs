namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4209 =
    | Foo of Foo4208
    | Bar

[<RequireQualifiedAccess>]
module Foo4209 =
    let foo: Foo4209 = Foo4209.Foo Foo4208.foo

    let tryGetFoo (foo: Foo4209) : Foo4208 option =
        match foo with
        | Foo4209.Foo foo -> Some foo
        | Foo4209.Bar -> None
