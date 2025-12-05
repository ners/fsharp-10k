namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo940 =
    | Foo of Foo939
    | Bar

[<RequireQualifiedAccess>]
module Foo940 =
    let foo: Foo940 = Foo940.Foo Foo939.foo

    let tryGetFoo (foo: Foo940) : Foo939 option =
        match foo with
        | Foo940.Foo foo -> Some foo
        | Foo940.Bar -> None
