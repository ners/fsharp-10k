namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4924 =
    | Foo of Foo4923
    | Bar

[<RequireQualifiedAccess>]
module Foo4924 =
    let foo: Foo4924 = Foo4924.Foo Foo4923.foo

    let tryGetFoo (foo: Foo4924) : Foo4923 option =
        match foo with
        | Foo4924.Foo foo -> Some foo
        | Foo4924.Bar -> None
