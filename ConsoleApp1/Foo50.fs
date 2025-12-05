namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo50 =
    | Foo of Foo49
    | Bar

[<RequireQualifiedAccess>]
module Foo50 =
    let foo: Foo50 = Foo50.Foo Foo49.foo

    let tryGetFoo (foo: Foo50) : Foo49 option =
        match foo with
        | Foo50.Foo foo -> Some foo
        | Foo50.Bar -> None
