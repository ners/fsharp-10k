namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4204 =
    | Foo of Foo4203
    | Bar

[<RequireQualifiedAccess>]
module Foo4204 =
    let foo: Foo4204 = Foo4204.Foo Foo4203.foo

    let tryGetFoo (foo: Foo4204) : Foo4203 option =
        match foo with
        | Foo4204.Foo foo -> Some foo
        | Foo4204.Bar -> None
