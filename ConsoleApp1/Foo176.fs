namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo176 =
    | Foo of Foo175
    | Bar

[<RequireQualifiedAccess>]
module Foo176 =
    let foo: Foo176 = Foo176.Foo Foo175.foo

    let tryGetFoo (foo: Foo176) : Foo175 option =
        match foo with
        | Foo176.Foo foo -> Some foo
        | Foo176.Bar -> None
