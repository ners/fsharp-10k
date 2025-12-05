namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4870 =
    | Foo of Foo4869
    | Bar

[<RequireQualifiedAccess>]
module Foo4870 =
    let foo: Foo4870 = Foo4870.Foo Foo4869.foo

    let tryGetFoo (foo: Foo4870) : Foo4869 option =
        match foo with
        | Foo4870.Foo foo -> Some foo
        | Foo4870.Bar -> None
