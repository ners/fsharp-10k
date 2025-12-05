namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo118 =
    | Foo of Foo117
    | Bar

[<RequireQualifiedAccess>]
module Foo118 =
    let foo: Foo118 = Foo118.Foo Foo117.foo

    let tryGetFoo (foo: Foo118) : Foo117 option =
        match foo with
        | Foo118.Foo foo -> Some foo
        | Foo118.Bar -> None
