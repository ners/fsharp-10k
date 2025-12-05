namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4508 =
    | Foo of Foo4507
    | Bar

[<RequireQualifiedAccess>]
module Foo4508 =
    let foo: Foo4508 = Foo4508.Foo Foo4507.foo

    let tryGetFoo (foo: Foo4508) : Foo4507 option =
        match foo with
        | Foo4508.Foo foo -> Some foo
        | Foo4508.Bar -> None
