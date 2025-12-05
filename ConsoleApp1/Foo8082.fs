namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8082 =
    | Foo of Foo8081
    | Bar

[<RequireQualifiedAccess>]
module Foo8082 =
    let foo: Foo8082 = Foo8082.Foo Foo8081.foo

    let tryGetFoo (foo: Foo8082) : Foo8081 option =
        match foo with
        | Foo8082.Foo foo -> Some foo
        | Foo8082.Bar -> None
