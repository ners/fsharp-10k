namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4218 =
    | Foo of Foo4217
    | Bar

[<RequireQualifiedAccess>]
module Foo4218 =
    let foo: Foo4218 = Foo4218.Foo Foo4217.foo

    let tryGetFoo (foo: Foo4218) : Foo4217 option =
        match foo with
        | Foo4218.Foo foo -> Some foo
        | Foo4218.Bar -> None
