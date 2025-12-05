namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4315 =
    | Foo of Foo4314
    | Bar

[<RequireQualifiedAccess>]
module Foo4315 =
    let foo: Foo4315 = Foo4315.Foo Foo4314.foo

    let tryGetFoo (foo: Foo4315) : Foo4314 option =
        match foo with
        | Foo4315.Foo foo -> Some foo
        | Foo4315.Bar -> None
