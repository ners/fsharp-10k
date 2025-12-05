namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4205 =
    | Foo of Foo4204
    | Bar

[<RequireQualifiedAccess>]
module Foo4205 =
    let foo: Foo4205 = Foo4205.Foo Foo4204.foo

    let tryGetFoo (foo: Foo4205) : Foo4204 option =
        match foo with
        | Foo4205.Foo foo -> Some foo
        | Foo4205.Bar -> None
