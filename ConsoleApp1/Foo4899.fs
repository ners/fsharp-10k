namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4899 =
    | Foo of Foo4898
    | Bar

[<RequireQualifiedAccess>]
module Foo4899 =
    let foo: Foo4899 = Foo4899.Foo Foo4898.foo

    let tryGetFoo (foo: Foo4899) : Foo4898 option =
        match foo with
        | Foo4899.Foo foo -> Some foo
        | Foo4899.Bar -> None
