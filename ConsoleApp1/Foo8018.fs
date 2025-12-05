namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8018 =
    | Foo of Foo8017
    | Bar

[<RequireQualifiedAccess>]
module Foo8018 =
    let foo: Foo8018 = Foo8018.Foo Foo8017.foo

    let tryGetFoo (foo: Foo8018) : Foo8017 option =
        match foo with
        | Foo8018.Foo foo -> Some foo
        | Foo8018.Bar -> None
