namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo315 =
    | Foo of Foo314
    | Bar

[<RequireQualifiedAccess>]
module Foo315 =
    let foo: Foo315 = Foo315.Foo Foo314.foo

    let tryGetFoo (foo: Foo315) : Foo314 option =
        match foo with
        | Foo315.Foo foo -> Some foo
        | Foo315.Bar -> None
