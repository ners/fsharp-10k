namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8080 =
    | Foo of Foo8079
    | Bar

[<RequireQualifiedAccess>]
module Foo8080 =
    let foo: Foo8080 = Foo8080.Foo Foo8079.foo

    let tryGetFoo (foo: Foo8080) : Foo8079 option =
        match foo with
        | Foo8080.Foo foo -> Some foo
        | Foo8080.Bar -> None
