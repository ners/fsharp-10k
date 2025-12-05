namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo306 =
    | Foo of Foo305
    | Bar

[<RequireQualifiedAccess>]
module Foo306 =
    let foo: Foo306 = Foo306.Foo Foo305.foo

    let tryGetFoo (foo: Foo306) : Foo305 option =
        match foo with
        | Foo306.Foo foo -> Some foo
        | Foo306.Bar -> None
