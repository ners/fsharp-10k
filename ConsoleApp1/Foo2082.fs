namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2082 =
    | Foo of Foo2081
    | Bar

[<RequireQualifiedAccess>]
module Foo2082 =
    let foo: Foo2082 = Foo2082.Foo Foo2081.foo

    let tryGetFoo (foo: Foo2082) : Foo2081 option =
        match foo with
        | Foo2082.Foo foo -> Some foo
        | Foo2082.Bar -> None
