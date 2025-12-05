namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4639 =
    | Foo of Foo4638
    | Bar

[<RequireQualifiedAccess>]
module Foo4639 =
    let foo: Foo4639 = Foo4639.Foo Foo4638.foo

    let tryGetFoo (foo: Foo4639) : Foo4638 option =
        match foo with
        | Foo4639.Foo foo -> Some foo
        | Foo4639.Bar -> None
