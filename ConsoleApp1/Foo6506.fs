namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6506 =
    | Foo of Foo6505
    | Bar

[<RequireQualifiedAccess>]
module Foo6506 =
    let foo: Foo6506 = Foo6506.Foo Foo6505.foo

    let tryGetFoo (foo: Foo6506) : Foo6505 option =
        match foo with
        | Foo6506.Foo foo -> Some foo
        | Foo6506.Bar -> None
