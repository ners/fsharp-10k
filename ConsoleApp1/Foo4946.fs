namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4946 =
    | Foo of Foo4945
    | Bar

[<RequireQualifiedAccess>]
module Foo4946 =
    let foo: Foo4946 = Foo4946.Foo Foo4945.foo

    let tryGetFoo (foo: Foo4946) : Foo4945 option =
        match foo with
        | Foo4946.Foo foo -> Some foo
        | Foo4946.Bar -> None
