namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4954 =
    | Foo of Foo4953
    | Bar

[<RequireQualifiedAccess>]
module Foo4954 =
    let foo: Foo4954 = Foo4954.Foo Foo4953.foo

    let tryGetFoo (foo: Foo4954) : Foo4953 option =
        match foo with
        | Foo4954.Foo foo -> Some foo
        | Foo4954.Bar -> None
