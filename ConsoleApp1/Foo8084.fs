namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8084 =
    | Foo of Foo8083
    | Bar

[<RequireQualifiedAccess>]
module Foo8084 =
    let foo: Foo8084 = Foo8084.Foo Foo8083.foo

    let tryGetFoo (foo: Foo8084) : Foo8083 option =
        match foo with
        | Foo8084.Foo foo -> Some foo
        | Foo8084.Bar -> None
