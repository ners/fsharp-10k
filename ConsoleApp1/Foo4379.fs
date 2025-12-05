namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4379 =
    | Foo of Foo4378
    | Bar

[<RequireQualifiedAccess>]
module Foo4379 =
    let foo: Foo4379 = Foo4379.Foo Foo4378.foo

    let tryGetFoo (foo: Foo4379) : Foo4378 option =
        match foo with
        | Foo4379.Foo foo -> Some foo
        | Foo4379.Bar -> None
