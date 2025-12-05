namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4647 =
    | Foo of Foo4646
    | Bar

[<RequireQualifiedAccess>]
module Foo4647 =
    let foo: Foo4647 = Foo4647.Foo Foo4646.foo

    let tryGetFoo (foo: Foo4647) : Foo4646 option =
        match foo with
        | Foo4647.Foo foo -> Some foo
        | Foo4647.Bar -> None
