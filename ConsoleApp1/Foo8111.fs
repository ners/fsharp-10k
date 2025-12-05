namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8111 =
    | Foo of Foo8110
    | Bar

[<RequireQualifiedAccess>]
module Foo8111 =
    let foo: Foo8111 = Foo8111.Foo Foo8110.foo

    let tryGetFoo (foo: Foo8111) : Foo8110 option =
        match foo with
        | Foo8111.Foo foo -> Some foo
        | Foo8111.Bar -> None
