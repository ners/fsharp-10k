namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4945 =
    | Foo of Foo4944
    | Bar

[<RequireQualifiedAccess>]
module Foo4945 =
    let foo: Foo4945 = Foo4945.Foo Foo4944.foo

    let tryGetFoo (foo: Foo4945) : Foo4944 option =
        match foo with
        | Foo4945.Foo foo -> Some foo
        | Foo4945.Bar -> None
