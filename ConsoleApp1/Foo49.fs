namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo49 =
    | Foo of Foo48
    | Bar

[<RequireQualifiedAccess>]
module Foo49 =
    let foo: Foo49 = Foo49.Foo Foo48.foo

    let tryGetFoo (foo: Foo49) : Foo48 option =
        match foo with
        | Foo49.Foo foo -> Some foo
        | Foo49.Bar -> None
